// Tests/CharleysNails.Web.Tests/Integration/StartupSeedingTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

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
            Assert.Equal(5, await db.AppointmentStatuses.CountAsync());
            Assert.Equal(4, await db.Services.CountAsync());
            Assert.Equal(1, await db.Salons.CountAsync());

            // Demo data
            Assert.Equal(0, await db.Users.CountAsync());
            Assert.Equal(0, await db.Appointments.CountAsync());
            Assert.Equal(0, await db.AppointmentRatings.CountAsync());
            Assert.Equal(0, await db.BlogPosts.CountAsync());
        }

        [Fact]
        public async Task DevelopmentHostSeedsReferenceAndDemoData()
        {
            using var factory = new TestWebApplicationFactory("Development");
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            Assert.Equal(5, await db.AppointmentStatuses.CountAsync());
            Assert.Equal(4, await db.Services.CountAsync());
            Assert.Equal(1, await db.Salons.CountAsync());

            Assert.True(await db.Users.AnyAsync());
            Assert.True(await db.Appointments.AnyAsync());
            Assert.True(await db.AppointmentRatings.AnyAsync());
            Assert.True(await db.BlogPosts.AnyAsync());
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
