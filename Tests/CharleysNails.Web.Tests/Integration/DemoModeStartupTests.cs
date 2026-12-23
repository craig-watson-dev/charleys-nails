// Tests/CharleysNails.Web.Tests/Integration/DemoModeStartupTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Web.Demo;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Demo mode start-up: the settings it insists on, and the daily reset.
    /// </summary>
    public class DemoModeStartupTests
    {
        [Theory]
        [InlineData("ConnectionStrings:DefaultConnection", null, "ConnectionStrings__DefaultConnection")]
        [InlineData("AllowedHosts", null, "AllowedHosts")]
        [InlineData("AllowedHosts", "*", "AllowedHosts")]
        [InlineData("AllowedHosts", "example.org;*", "AllowedHosts")]
        [InlineData("SeedAccounts:Password", "", "SeedAccounts__Password")]
        [InlineData("SeedAccounts:AdminPassword", TestWebApplicationFactory.SeedPassword, "SeedAccounts__AdminPassword")]
        public void ShouldRefuseToStartWithUnsafeSettings(string key, string? value, string expectedInMessage)
        {
            using var factory = new DemoWebApplicationFactory((key, value));

            var error = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

            Assert.Contains("DemoMode is on", error.ToString(), StringComparison.Ordinal);
            Assert.Contains(expectedInMessage, error.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ShouldStartInProductionWithoutABrevoKey()
        {
            using var factory = new DemoWebApplicationFactory(("Brevo:ApiKey", string.Empty));

            (await factory.CreateClient().GetAsync("/")).EnsureSuccessStatusCode();
        }

        [Fact]
        public void ProductionWithoutABrevoKeyShouldStillRefuseToStartOutsideDemoMode()
        {
            using var root = new TestWebApplicationFactory("Production");
            using var factory = root.WithWebHostBuilder(builder => builder.UseSetting("Brevo:ApiKey", string.Empty));

            var error = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

            Assert.Contains("Brevo:ApiKey is required", error.ToString(), StringComparison.Ordinal);
        }

        // EF refuses to migrate at startup when the running app's model differs from the
        // migrations. Comparing them needs the SQL Server provider but no connection.
        [Fact]
        public void TheMigrationsShouldMatchTheRunningAppsModel()
        {
            using var factory = new DemoWebApplicationFactory();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Server=unused-by-tests")
                .UseApplicationServiceProvider(factory.Services)
                .Options;
            using var db = new ApplicationDbContext(options);

            Assert.False(db.Database.HasPendingModelChanges());
        }

        [Fact]
        public async Task FirstStartShouldSeedDemoDataAndRecordTheReset()
        {
            using var factory = new DemoWebApplicationFactory();
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);

            var expected = SeedAccounts.Demo.Select(x => x.Email).Append(SeedAccounts.AdminEmail).Order();
            Assert.Equal(expected, (await db.Users.Select(x => x.Email!).ToListAsync()).Order());
            Assert.True(await db.Appointments.AnyAsync());
            Assert.True(await db.BlogPosts.AnyAsync());
            Assert.NotNull((await db.DemoStates.SingleAsync()).LastResetOn);
        }

        [Fact]
        public async Task ARestartWithinADayShouldKeepTheData()
        {
            using var factory = new DemoWebApplicationFactory();
            await MakeVisitorChangesAsync(factory, lastResetOn: DateTime.UtcNow.AddHours(-23));

            await RestartAsync(factory);

            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);
            Assert.Equal("Changed by a visitor", (await db.Salons.SingleAsync()).Name);
            Assert.Equal(1, await db.DemoEmails.CountAsync());
        }

        // A null time means an earlier reset was interrupted, so it must run again.
        [Theory]
        [InlineData(-25)]
        [InlineData(null)]
        public async Task AnOldOrInterruptedResetShouldWipeAndReseed(int? lastResetHoursFromNow)
        {
            using var factory = new DemoWebApplicationFactory();
            var before = DateTime.UtcNow;
            var upload = Path.Combine(factory.UploadsFolder, "visitor.png");
            await MakeVisitorChangesAsync(
                factory,
                lastResetHoursFromNow == null ? null : before.AddHours(lastResetHoursFromNow.Value));
            await File.WriteAllTextAsync(upload, "image");

            await RestartAsync(factory);

            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);
            Assert.NotEqual("Changed by a visitor", (await db.Salons.SingleAsync()).Name);
            Assert.Equal(0, await db.DemoEmails.CountAsync());
            Assert.False(await db.Users.AnyAsync(x => x.Email == "visitor@example.com"));
            Assert.Equal(SeedAccounts.Demo.Count + 1, await db.Users.CountAsync());
            Assert.Equal(0, await db.BlogPosts.IgnoreQueryFilters().CountAsync(x => x.IsDeleted));
            Assert.False(File.Exists(upload));
            Assert.True((await db.DemoStates.SingleAsync()).LastResetOn >= before);
        }

        [Fact]
        public async Task ShouldRefuseADatabaseThatDemoModeDidNotCreate()
        {
            using var factory = new DemoWebApplicationFactory();
            await MakeVisitorChangesAsync(factory, lastResetOn: null);
            using (var scope = factory.Services.CreateScope())
            {
                var db = GetDb(scope);
                db.DemoStates.RemoveRange(db.DemoStates);
                await db.SaveChangesAsync();
            }

            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => RestartAsync(factory));

            Assert.Contains("refuses to use this one", error.Message, StringComparison.Ordinal);
            using var check = factory.Services.CreateScope();
            Assert.Equal("Changed by a visitor", (await GetDb(check).Salons.SingleAsync()).Name);
            Assert.False(await GetDb(check).DemoStates.AnyAsync());
        }

        // Otherwise the login panel would show a password that no longer works.
        [Fact]
        public async Task ChangedPasswordSettingsShouldApplyAtTheNextStart()
        {
            const string NewShared = "Changed#Shared1";
            const string NewAdmin = "Changed#Owner1";
            using var factory = new DemoWebApplicationFactory();
            factory.CreateClient();

            var configuration = factory.Services.GetRequiredService<IConfiguration>();
            configuration["SeedAccounts:Password"] = NewShared;
            configuration["SeedAccounts:AdminPassword"] = NewAdmin;
            await RestartAsync(factory);

            await factory.SignInAsync(SeedAccounts.DemoAdminEmail, NewShared);
            await factory.SignInAsync(SeedAccounts.AdminEmail, NewAdmin);
        }

        [Fact]
        public async Task TheOwnersAccountShouldNotUseTheSharedPassword()
        {
            using var factory = new DemoWebApplicationFactory(("SeedAccounts:AdminPassword", null));
            factory.CreateClient();

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync(SeedAccounts.AdminEmail);

            Assert.NotNull(admin!.PasswordHash);
            Assert.False(await userManager.CheckPasswordAsync(admin, TestWebApplicationFactory.SeedPassword));
        }

        private static ApplicationDbContext GetDb(IServiceScope scope)
            => scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // The in-memory database lives as long as the host, so run the start-up step again.
        private static async Task RestartAsync(DemoWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();
            await DemoStartup.RunAsync(scope.ServiceProvider);
        }

        private static async Task MakeVisitorChangesAsync(DemoWebApplicationFactory factory, DateTime? lastResetOn)
        {
            factory.CreateClient();
            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);

            (await db.Salons.SingleAsync()).Name = "Changed by a visitor";
            (await db.Services.FirstAsync()).ImageUrl = "/Images/Uploads/visitor.png";
            (await db.BlogPosts.FirstAsync()).IsDeleted = true;
            db.Users.Add(new ApplicationUser { UserName = "visitor@example.com", Email = "visitor@example.com" });
            db.DemoEmails.Add(new DemoEmail { ToEmail = "a@example.com", Subject = "s", HtmlBody = "b" });
            (await db.DemoStates.SingleAsync()).LastResetOn = lastResetOn;
            await db.SaveChangesAsync();
        }
    }
}
