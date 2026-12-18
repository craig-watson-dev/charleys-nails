// Tests/CharleysNails.Web.Tests/Infrastructure/TestWebApplicationFactory.cs

namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.Collections.Generic;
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
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;

    /// <summary>
    /// Runs the real Startup pipeline against a private EF InMemory database, in a chosen
    /// hosting environment. Email is always the no-op sender and config overrides any
    /// developer user-secrets, so tests never send real mail.
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Startup>
    {
        public const string SeedPassword = "Test#Passw0rd!";

        private readonly string environmentName;
        private readonly string databaseName = "web-tests-" + Guid.NewGuid().ToString("N");

        public TestWebApplicationFactory(string environmentName)
        {
            this.environmentName = environmentName;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(this.environmentName);

            builder.ConfigureAppConfiguration(config =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    // Placeholder so Startup's "key required in Production" guard passes;
                    // the email services are replaced with the no-op sender below.
                    ["Brevo:ApiKey"] = "test-placeholder-not-a-real-key",
                    ["SeedAccounts:Password"] = SeedPassword,
                }));

            builder.ConfigureTestServices(services =>
            {
                // Replace the SQL Server registration with a private in-memory database.
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.AddDbContext<ApplicationDbContext>(
                    options => options.UseInMemoryDatabase(this.databaseName));

                // Never send real email from tests.
                services.RemoveAll<IEmailService>();
                services.RemoveAll<IEmailSender>();
                services.AddTransient<IEmailService, NullEmailService>();
                services.AddTransient<IEmailSender, NullEmailService>();

                // Use a throwaway key ring instead of the developer's real (DPAPI-protected) one.
                services.AddDataProtection().PersistKeysToFileSystem(
                    new DirectoryInfo(Path.Combine(Path.GetTempPath(), "cn-web-tests-keys", this.databaseName)));
            });
        }
    }
}
