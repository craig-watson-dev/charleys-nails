// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/AppointmentsSeederTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The sample appointments are spread around the day they are created on, so they must avoid
    /// closed days and each other whichever weekday that is.
    /// </summary>
    public class AppointmentsSeederTests : BaseServiceTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(28)]
        [InlineData(1, 1)]
        [InlineData(18, 12)]
        [InlineData(24, 12)]
        [InlineData(25, 12)]
        [InlineData(26, 12)]
        public async Task SampleAppointmentsShouldBeOnSeparateOpenDays(int dayOfMonth, int month = 6)
        {
            var now = new DateTimeOffset(2026, month, dayOfMonth, 20, 0, 0, TimeSpan.Zero);
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);
            this.DbContext.AppointmentStatuses.AddRange(
                new[]
                {
                    GlobalConstants.AppointmentStatuses.Pending,
                    GlobalConstants.AppointmentStatuses.Confirmed,
                    GlobalConstants.AppointmentStatuses.Declined,
                    GlobalConstants.AppointmentStatuses.Cancelled,
                    GlobalConstants.AppointmentStatuses.Completed,
                    GlobalConstants.AppointmentStatuses.NoShow,
                }.Select(x => new AppointmentStatus { Name = x }));
            this.DbContext.Users.AddRange(
                new[] { "sam.patel@example.com", "casey.customer@example.com", "jordan.lee@example.com" }
                    .Select(x => new ApplicationUser { UserName = x, Email = x }));
            await this.DbContext.SaveChangesAsync();
            using var provider = new ServiceCollection()
                .AddSingleton<TimeProvider>(new FixedTime(now))
                .BuildServiceProvider();

            await new AppointmentsSeeder().SeedAsync(this.DbContext, provider);

            var appointments = await this.DbContext.Appointments
                .Select(x => new { x.ScheduledFor, x.AppointmentStatus.Name })
                .ToListAsync();
            Assert.True(appointments.Count > 60);
            Assert.DoesNotContain(appointments, x => x.ScheduledFor.DayOfWeek == DayOfWeek.Sunday);
            Assert.All(appointments, x => Assert.Null(BcHolidays.GetName(DateOnly.FromDateTime(x.ScheduledFor.DateTime))));
            Assert.Equal(appointments.Count, appointments.Select(x => x.ScheduledFor.Date).Distinct().Count());
            Assert.DoesNotContain(
                appointments,
                x => x.Name == GlobalConstants.AppointmentStatuses.Completed && x.ScheduledFor.Date >= now.Date);
        }

        private sealed class FixedTime(DateTimeOffset now) : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => now;
        }
    }
}
