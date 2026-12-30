// Tests/CharleysNails.Web.Tests/Integration/AppointmentTimeTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Appointment times are Pacific wall-clock times, so the pages must compare them with the
    /// application clock. The clock here is set far from the real time to show which one is used.
    /// </summary>
    public class AppointmentTimeTests
    {
        private const string Email = "time-test@example.com";

        private static readonly DateTimeOffset Now = new(2040, 1, 2, 12, 0, 0, TimeSpan.Zero);

        [Theory]
        [InlineData(-60, "true", "Monday, 2 January 2040", "11:00 AM")]
        [InlineData(60, "false", "Monday, 2 January 2040", "1:00 PM")]
        public async Task PagesShouldUseTheApplicationClock(int startOffsetMinutes, string expected, string date, string time)
        {
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(clock: new FakeClock(Now));
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);

            int id;
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var appointment = new Appointment
                {
                    UserId = userId,
                    ServiceId = await db.Services.Select(x => x.Id).FirstAsync(),
                    AppointmentStatusId = await db.AppointmentStatuses.Select(x => x.Id).FirstAsync(),
                    ScheduledFor = Now.AddMinutes(startOffsetMinutes),
                };
                db.Appointments.Add(appointment);
                await db.SaveChangesAsync();
                id = appointment.Id;
            }

            var client = await factory.SignInAsync(Email);

            // The details page must not split the time from its AM or PM.
            foreach (var (url, dateAndTime) in new[]
            {
                ("/Appointments", $"{date} {time}"),
                ($"/Appointments/Details/{id}", $"{date} <span class=\"text-nowrap\">{time}</span>"),
            })
            {
                var html = await client.GetStringAsync(url);
                Assert.Contains($"data-past=\"{expected}\"", html);
                Assert.Contains(dateAndTime, html);
            }
        }
    }
}
