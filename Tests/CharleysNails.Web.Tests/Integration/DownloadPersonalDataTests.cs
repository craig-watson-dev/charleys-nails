// Tests/CharleysNails.Web.Tests/Integration/DownloadPersonalDataTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The personal data download is JSON that a person can also read.
    /// </summary>
    public class DownloadPersonalDataTests
    {
        private const string Email = "casey+nails@example.com";

        [Fact]
        public async Task DownloadShouldBeReadableJson()
        {
            using var response = await DownloadAsync(withAppointments: true);
            var json = (await response.Content.ReadAsStringAsync()).ReplaceLineEndings("\n");

            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
            Assert.Equal("CharleysNails-PersonalData-2040-01-02.json", response.Content.Headers.ContentDisposition?.FileName);
            Assert.Equal(
                """
                {
                  "First name": "Casey",
                  "Last name": "Customer",
                  "Username": "casey+nails@example.com",
                  "Email": "casey+nails@example.com",
                  "Email confirmed": "Yes",
                  "Phone number": "555-0123",
                  "Phone number confirmed": "No",
                  "Two-factor enabled": "No",
                  "Appointments": [
                    {
                      "Date": "Thursday, 05 January 2040 2:30 PM",
                      "Service": "Gel & Shine",
                      "Nail art": "No",
                      "Price": "$45.00",
                      "Status": "Confirmed"
                    },
                    {
                      "Date": "Tuesday, 20 December 2039 11:00 AM",
                      "Service": "Gel & Shine",
                      "Nail art": "No",
                      "Price": "$45.00",
                      "Status": "No-show"
                    },
                    {
                      "Date": "Thursday, 01 December 2039 10:00 AM",
                      "Service": "Old Manicure",
                      "Nail art": "Yes",
                      "Price": "$30.50",
                      "Status": "Completed"
                    },
                    {
                      "Date": "Tuesday, 01 November 2039 9:00 AM",
                      "Service": "Gel & Shine",
                      "Nail art": "No",
                      "Price": "$40.00",
                      "Status": "Completed"
                    }
                  ],
                  "Reviews": [
                    {
                      "Service": "Old Manicure",
                      "Appointment date": "Thursday, 01 December 2039 10:00 AM",
                      "Rating": "5 out of 5",
                      "Review": "Lovely, I'll be back!"
                    },
                    {
                      "Service": "Gel & Shine",
                      "Appointment date": "Tuesday, 01 November 2039 9:00 AM",
                      "Rating": "4 out of 5",
                      "Review": null
                    }
                  ]
                }
                """.ReplaceLineEndings("\n"),
                json);
        }

        // The labels are listed by hand, so a personal data property added later could be missed.
        [Fact]
        public async Task DownloadShouldIncludeEveryPersonalDataPropertyExceptTheId()
        {
            using var response = await DownloadAsync();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

            var expected = typeof(ApplicationUser).GetProperties()
                .Count(x => Attribute.IsDefined(x, typeof(PersonalDataAttribute)) && x.Name != nameof(ApplicationUser.Id));

            // The two lists are not properties of the user, and are empty without any bookings.
            Assert.Equal(expected + 2, json.RootElement.EnumerateObject().Count());
            Assert.Equal(0, json.RootElement.GetProperty("Appointments").GetArrayLength());
            Assert.Equal(0, json.RootElement.GetProperty("Reviews").GetArrayLength());
        }

        private static async Task<HttpResponseMessage> DownloadAsync(bool withAppointments = false)
        {
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(clock: new FakeClock(new DateTimeOffset(2040, 1, 2, 12, 0, 0, TimeSpan.Zero)));
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            if (withAppointments)
            {
                var otherId = await factory.CreateUserAsync("other@example.com", GlobalConstants.CustomerRoleName);
                await AddAppointmentsAsync(factory, userId, otherId);
            }

            var client = await factory.SignInAsync(Email);

            var response = await client.PostWithTokenAsync("/Identity/Account/Manage/DownloadPersonalData");
            response.EnsureSuccessStatusCode();
            await response.Content.LoadIntoBufferAsync();
            return response;
        }

        // One service has since been removed, and another customer has a review that must not appear.
        private static async Task AddAppointmentsAsync(WebApplicationFactory<Program> factory, string userId, string otherId)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var statuses = await db.AppointmentStatuses.ToDictionaryAsync(x => x.Name, x => x.Id);
            var current = new Service { Name = "Gel & Shine", Description = "Test", Price = 45, DurationMinutes = 30 };
            var removed = new Service { Name = "Old Manicure", Description = "Test", Price = 35, DurationMinutes = 30, IsDeleted = true };

            Appointment Create(string user, Service service, DateTimeOffset date, decimal price, string status, bool nailArt = false) => new()
            {
                UserId = user,
                Service = service,
                ScheduledFor = date,
                PriceAtBooking = price,
                AppointmentStatusId = statuses[status],
                HasNailArt = nailArt,
            };

            var oldest = Create(userId, current, new DateTimeOffset(2039, 11, 1, 9, 0, 0, TimeSpan.Zero), 40m, GlobalConstants.AppointmentStatuses.Completed);
            var middle = Create(userId, removed, new DateTimeOffset(2039, 12, 1, 10, 0, 0, TimeSpan.Zero), 30.5m, GlobalConstants.AppointmentStatuses.Completed, nailArt: true);
            var upcoming = Create(userId, current, new DateTimeOffset(2040, 1, 5, 14, 30, 0, TimeSpan.Zero), 45m, GlobalConstants.AppointmentStatuses.Confirmed);
            var missed = Create(userId, current, new DateTimeOffset(2039, 12, 20, 11, 0, 0, TimeSpan.Zero), 45m, GlobalConstants.AppointmentStatuses.NoShow);
            var other = Create(otherId, current, new DateTimeOffset(2039, 12, 2, 10, 0, 0, TimeSpan.Zero), 45m, GlobalConstants.AppointmentStatuses.Completed);

            db.Appointments.AddRange(oldest, middle, upcoming, missed, other);
            db.AppointmentRatings.AddRange(
                new AppointmentRating { Appointment = oldest, RatingValue = 4 },
                new AppointmentRating { Appointment = middle, RatingValue = 5, ReviewText = "Lovely, I'll be back!" },
                new AppointmentRating { Appointment = other, RatingValue = 1, ReviewText = "Someone else's review" });
            await db.SaveChangesAsync();
        }
    }
}
