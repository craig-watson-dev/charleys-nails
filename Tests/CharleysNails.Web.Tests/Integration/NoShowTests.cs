// Tests/CharleysNails.Web.Tests/Integration/NoShowTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class NoShowTests
    {
        private const string StaffEmail = "no-show-staff@example.com";
        private const string CustomerEmail = "no-show-customer@example.com";
        private const string NoShowButton = "data-status=\"No-show\">No-show</button>";
        private const string NoShowBadge = "badge-brand-no-show\">No-show</span>";

        [Theory]
        [InlineData(GlobalConstants.AdministratorRoleName)]
        [InlineData(GlobalConstants.SalonManagerRoleName)]
        public async Task StaffCanMarkAPastAppointmentAndTheCustomerCannotReviewIt(string roleName)
        {
            using var factory = new TestWebApplicationFactory("Staging");
            await factory.CreateUserAsync(StaffEmail, roleName);
            var id = await CreatePastAppointmentAsync(factory);
            var staff = await factory.SignInAsync(StaffEmail);
            var customer = await factory.SignInAsync(CustomerEmail);
            var staffPage = "/Staff/Appointments/DetailsPanel/" + id;
            Assert.Contains(NoShowButton, await staff.GetStringAsync(staffPage), StringComparison.Ordinal);
            Assert.DoesNotContain(NoShowButton, await customer.GetStringAsync("/Appointments/Details/" + id), StringComparison.Ordinal);

            var response = await staff.PostWithTokenAsync($"/Staff/Appointments/SetStatus?id={id}&statusName=No-show");

            Assert.Contains("\"success\":true", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            var tile = await staff.GetStringAsync(staffPage);
            Assert.Contains(NoShowBadge, tile, StringComparison.Ordinal);
            Assert.DoesNotContain("statusActionBtn", tile, StringComparison.Ordinal);

            foreach (var list in new[] { await staff.GetStringAsync("/Staff/Appointments"), await customer.GetStringAsync("/Appointments") })
            {
                Assert.Contains("<option value=\"No-show\">No-show</option>", list, StringComparison.Ordinal);
                Assert.Contains(NoShowBadge, list, StringComparison.Ordinal);
            }

            var review = await customer.PostWithTokenAsync(
                "/Appointments/SubmitRating",
                new Dictionary<string, string> { ["id"] = $"{id}", ["ratingValue"] = "5" });
            Assert.Equal(HttpStatusCode.BadRequest, review.StatusCode);
        }

        [Theory]
        [InlineData(-2, true)]
        [InlineData(2, false)]
        public async Task OnlyAPastAppointmentShouldAskBeforeTheStatusChanges(int days, bool asks)
        {
            using var factory = new TestWebApplicationFactory("Staging");
            await factory.CreateUserAsync(StaffEmail, GlobalConstants.AdministratorRoleName);
            var id = await CreateAppointmentAsync(factory, days);
            var staff = await factory.SignInAsync(StaffEmail);

            var page = await staff.GetStringAsync("/Staff/Appointments/Details/" + id);

            Assert.Contains("statusActionBtn", page, StringComparison.Ordinal);
            Assert.Equal(asks, page.Contains("Are you sure? This can't be undone.", StringComparison.Ordinal));
            Assert.Equal(asks, page.Contains("data-confirm=\"true\"", StringComparison.Ordinal));
        }

        [Fact]
        public async Task CustomersCannotMarkANoShow()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var id = await CreatePastAppointmentAsync(factory);
            var customer = await factory.SignInAsync(CustomerEmail);

            await customer.PostWithTokenAsync($"/Staff/Appointments/SetStatus?id={id}&statusName=No-show");

            Assert.DoesNotContain(NoShowBadge, await customer.GetStringAsync("/Appointments/Details/" + id), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheDashboardShouldShowThisMonthsNoShows()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            await factory.CreateUserAsync(StaffEmail, GlobalConstants.AdministratorRoleName);
            var staff = await factory.SignInAsync(StaffEmail);

            var page = await staff.GetStringAsync("/Staff/Dashboard");

            Assert.Contains("No-shows This Month", page, StringComparison.Ordinal);
        }

        private static Task<int> CreatePastAppointmentAsync(TestWebApplicationFactory factory)
            => CreateAppointmentAsync(factory, -2);

        private static async Task<int> CreateAppointmentAsync(TestWebApplicationFactory factory, int days)
        {
            var customerId = await factory.CreateUserAsync(CustomerEmail, GlobalConstants.CustomerRoleName);
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var appointment = new Appointment
            {
                UserId = customerId,
                ServiceId = await db.Services.Select(x => x.Id).FirstAsync(),
                ScheduledFor = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(days).AddHours(11), TimeSpan.Zero),
                AppointmentStatusId = await db.AppointmentStatuses
                    .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Confirmed)
                    .Select(x => x.Id)
                    .SingleAsync(),
            };
            db.Add(appointment);
            await db.SaveChangesAsync();
            return appointment.Id;
        }
    }
}
