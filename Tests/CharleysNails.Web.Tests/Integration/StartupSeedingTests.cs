// Tests/CharleysNails.Web.Tests/Integration/StartupSeedingTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    using AppointmentSettings = CharleysNails.Data.Common.GlobalConstants.AppointmentSettings;

    /// <summary>
    /// Startup seeding is split: reference data the app needs to run (roles, appointment
    /// statuses, services, the salon) is seeded in every environment; demo data (accounts,
    /// appointments, ratings, blog posts) only in Development.
    /// </summary>
    public class StartupSeedingTests
    {
        [Fact]
        public async Task NonDevelopmentHostSeedsReferenceDataOnly()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            factory.CreateClient(); // starts the host, which runs startup seeding

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Reference data
            Assert.Equal(3, await db.Roles.CountAsync());
            Assert.Equal(6, await db.AppointmentStatuses.CountAsync());
            Assert.Equal(4, await db.Services.CountAsync());
            Assert.Equal(1, await db.Salons.CountAsync());

            // Demo data
            Assert.Equal(0, await db.Users.CountAsync());
            Assert.Equal(0, await db.Appointments.CountAsync());
            Assert.Equal(0, await db.AppointmentRatings.CountAsync());
            Assert.Equal(0, await db.BlogPosts.CountAsync());
        }

        // A database from before the No-show status was added has only the older ones.
        [Fact]
        public async Task SeedingShouldAddMissingStatusesToAnExistingDatabase()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            factory.CreateClient();
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Remove(await db.AppointmentStatuses.SingleAsync(x => x.Name == "No-show"));
            await db.SaveChangesAsync();
            var before = await db.AppointmentStatuses.Select(x => x.Id).ToListAsync();

            await new AppointmentStatusesSeeder().SeedAsync(db, scope.ServiceProvider);
            await db.SaveChangesAsync();

            var after = await db.AppointmentStatuses.OrderBy(x => x.DisplayOrder).ToListAsync();
            Assert.Equal(6, after.Count);
            Assert.Equal("No-show", after[^1].Name);
            Assert.Subset(after.Select(x => x.Id).ToHashSet(), before.ToHashSet());
        }

        [Fact]
        public async Task DevelopmentHostSeedsReferenceAndDemoData()
        {
            using var factory = new TestWebApplicationFactory("Development");
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            Assert.Equal(6, await db.AppointmentStatuses.CountAsync());
            Assert.Equal(4, await db.Services.CountAsync());
            Assert.Equal(1, await db.Salons.CountAsync());

            Assert.True(await db.Users.AnyAsync());
            Assert.True(await db.Appointments.AnyAsync());
            Assert.True(await db.AppointmentRatings.AnyAsync());
            Assert.True(await db.BlogPosts.AnyAsync());
        }

        // A fresh Development database must show a populated staff dashboard: the charts
        // cover the last 12 months, so each month before the current one needs seeded
        // visits. (The current month can be empty on its first days.)
        [Fact]
        public async Task DevelopmentSeedPopulatesTheDashboardForThePastYear()
        {
            using var factory = new TestWebApplicationFactory("Development");
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var appointments = scope.ServiceProvider.GetRequiredService<IAppointmentsService>();

            var dashboard = await appointments.GetDashboardDataAsync();
            var pastMonthCounts = dashboard.AppointmentsByMonth.Take(11).ToList();
            var pastMonthRevenue = dashboard.RevenueByMonth.Take(11).ToList();

            Assert.Equal(12, dashboard.AppointmentsByMonth.Count);
            Assert.All(pastMonthCounts, count => Assert.True(count >= 2, $"month has {count} appointments"));
            Assert.All(pastMonthRevenue, revenue => Assert.True(revenue > 0));
        }

        // The seeder used to put every visit at a fixed hour, which was before opening time on
        // weekdays and could run past closing time on weekends.
        [Fact]
        public async Task SeededAppointmentsShouldFitOpeningHoursWithoutOverlapping()
        {
            using var factory = new TestWebApplicationFactory("Development");
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var appointments = (await db.Appointments
                .Select(x => new { x.ScheduledFor, x.Service.DurationMinutes, x.HasNailArt })
                .ToListAsync())
                .Select(x => (
                    Start: x.ScheduledFor,
                    End: x.ScheduledFor.AddMinutes(AppointmentDuration.GetTotalMinutes(x.DurationMinutes, x.HasNailArt))))
                .OrderBy(x => x.Start)
                .ToList();

            Assert.NotEmpty(appointments);
            Assert.All(appointments, x =>
            {
                var hours = AppointmentSettings.GetOpeningHours(DateOnly.FromDateTime(x.Start.DateTime));
                Assert.True(hours != null, $"{x.Start:ddd yyyy-MM-dd} is a closed day");
                var day = new DateTimeOffset(x.Start.Date, TimeSpan.Zero);
                var open = day.AddHours(hours!.Value.Open);
                var close = day.AddHours(hours.Value.Close);

                Assert.True(x.Start >= open && x.End <= close, $"{x.Start:ddd yyyy-MM-dd HH:mm} to {x.End:HH:mm} is outside opening hours");
            });

            Assert.All(
                appointments.Zip(appointments.Skip(1)),
                pair => Assert.True(
                    pair.First.End.AddMinutes(AppointmentSettings.BufferMinutes) <= pair.Second.Start,
                    $"appointments overlap on {pair.Second.Start:yyyy-MM-dd}"));
        }

        // Seeded people must be fictitious: example.com is reserved for documentation,
        // so no demo account can carry a real person's address.
        [Fact]
        public async Task DemoAccountsUseOnlyExampleDotComAddresses()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var emails = await db.Users.Select(u => u.Email!).OrderBy(e => e).ToListAsync();

            Assert.Equal(7, emails.Count);
            Assert.All(emails, e => Assert.EndsWith("@example.com", e));

            // The dev login panel must offer exactly the seeded accounts.
            var loginPage = await client.GetStringAsync("/Identity/Account/Login");
            var panelEmails = Regex.Matches(loginPage, "<a href=\"#\" class=\"dev-login[^>]*data-email=\"([^\"]+)\"")
                .Select(m => m.Groups[1].Value)
                .OrderBy(e => e)
                .ToList();

            Assert.Equal(emails, panelEmails);
        }
    }
}
