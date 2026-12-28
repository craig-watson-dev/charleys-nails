// Tests/CharleysNails.Web.Tests/Integration/ConfirmAgainTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Staff should be told why a cancelled appointment cannot be confirmed again.
    /// </summary>
    public class ConfirmAgainTests
    {
        private const string StaffEmail = "confirm-test@example.com";

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task StaffShouldBeToldWhenTheTimeIsTaken(bool isTaken)
        {
            using var factory = new TestWebApplicationFactory("Development");
            var userId = await factory.CreateUserAsync(StaffEmail, GlobalConstants.AdministratorRoleName);
            var start = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(400).AddHours(17), TimeSpan.Zero);
            int id;
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var serviceId = await db.Services.Select(x => x.Id).FirstAsync();
                var statuses = await db.AppointmentStatuses.ToDictionaryAsync(x => x.Name, x => x.Id);
                Appointment Create(string status) => new()
                {
                    UserId = userId,
                    ServiceId = serviceId,
                    ScheduledFor = start,
                    AppointmentStatusId = statuses[status],
                };

                var cancelled = Create(GlobalConstants.AppointmentStatuses.Cancelled);
                db.Add(cancelled);
                if (isTaken)
                {
                    db.Add(Create(GlobalConstants.AppointmentStatuses.Confirmed));
                }

                await db.SaveChangesAsync();
                id = cancelled.Id;
            }

            var client = await factory.SignInAsync(StaffEmail);
            var response = await client.PostWithTokenAsync(
                $"/Staff/Appointments/SetStatus?id={id}&statusName=Confirmed",
                new Dictionary<string, string>());
            var json = await response.Content.ReadAsStringAsync();

            Assert.Contains(isTaken ? "\"success\":false" : "\"success\":true", json, StringComparison.Ordinal);
            Assert.Equal(isTaken, json.Contains("Another booking now has this time", StringComparison.Ordinal));
        }
    }
}
