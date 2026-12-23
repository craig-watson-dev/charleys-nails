// Tests/CharleysNails.Web.Tests/Infrastructure/TestWebApplicationFactory.cs

namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.IO;

    using CharleysNails.Data;
    using CharleysNails.Services.Messaging;
    using Microsoft.AspNetCore.DataProtection;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity.UI.Services;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;

    /// <summary>
    /// Runs the real Program.cs pipeline against a private EF InMemory database, in a chosen
    /// hosting environment. Email is always the no-op sender and config overrides any
    /// developer user-secrets, so tests never send real mail.
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        public const string SeedPassword = "Test#Passw0rd!";

        private readonly string environmentName;
        private readonly bool keepAppEmailServices;
        private readonly string databaseName = "web-tests-" + Guid.NewGuid().ToString("N");

        public TestWebApplicationFactory(string environmentName)
            : this(environmentName, keepAppEmailServices: false)
        {
        }

        // Only for hosts that are certain not to send: the app's own choice of sender stays in place.
        protected TestWebApplicationFactory(string environmentName, bool keepAppEmailServices)
        {
            this.environmentName = environmentName;
            this.keepAppEmailServices = keepAppEmailServices;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(this.environmentName);

            // Program.cs reads configuration while it registers services, before any
            // ConfigureAppConfiguration callback would run. UseSetting values are passed
            // to the app as host configuration, so they are visible from the start.
            // The Brevo key is a placeholder so the "key required in Production" guard
            // passes; the email services are replaced with the no-op sender below.
            builder.UseSetting("Brevo:ApiKey", "test-placeholder-not-a-real-key");
            builder.UseSetting("SeedAccounts:Password", SeedPassword);

            builder.ConfigureTestServices(services =>
            {
                // Replace the SQL Server registration with a private in-memory database.
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(
                    options => options.UseInMemoryDatabase(this.databaseName));

                // Never send real email from tests.
                if (!this.keepAppEmailServices)
                {
                    services.RemoveAll<IEmailService>();
                    services.RemoveAll<IEmailSender>();
                    services.AddTransient<IEmailService, NullEmailService>();
                    services.AddTransient<IEmailSender, NullEmailService>();
                }

                // Use a throwaway key ring instead of the developer's real (DPAPI-protected) one.
                services.AddDataProtection().PersistKeysToFileSystem(
                    new DirectoryInfo(Path.Combine(Path.GetTempPath(), "cn-web-tests-keys", this.databaseName)));
            });
        }
    }
}
