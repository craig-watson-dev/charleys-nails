// Tests/CharleysNails.Web.Tests/Infrastructure/DemoWebApplicationFactory.cs

namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;

    using CharleysNails.Web.Demo;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    /// <summary>
    /// Runs the app as it is deployed for the public demo: Production with DemoMode on. The
    /// app chooses its own email service here. The web root is a temporary folder, so image
    /// uploads and resets never touch the developer's files.
    /// </summary>
    public sealed class DemoWebApplicationFactory : TestWebApplicationFactory
    {
        public const string AdminPassword = "Owner#Passw0rd!";

        private readonly Dictionary<string, string?> settings = new()
        {
            ["DemoMode"] = "true",
            ["AllowedHosts"] = "localhost",
            ["ConnectionStrings:DefaultConnection"] = "Server=unused-by-tests",
            ["SeedAccounts:AdminPassword"] = AdminPassword,
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoWebApplicationFactory"/> class.
        /// </summary>
        /// <param name="overrides">Settings to change; a null value leaves the setting out.</param>
        public DemoWebApplicationFactory(params (string Key, string? Value)[] overrides)
            : base("Production", keepAppEmailServices: true)
        {
            foreach (var (key, value) in overrides)
            {
                this.settings[key] = value;
            }

            Directory.CreateDirectory(this.UploadsFolder);
        }

        public string WebRoot { get; } = Path.Combine(Path.GetTempPath(), "cn-demo-tests-" + Guid.NewGuid().ToString("N"));

        public string UploadsFolder => Path.Combine(this.WebRoot, "Images", "Uploads");

        /// <summary>
        /// Gets or sets a value indicating whether clients are created only once the background
        /// startup has finished. If it fails, creating the client throws its error.
        /// </summary>
        public bool WaitForStartup { get; set; } = true;

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);
            if (this.WaitForStartup)
            {
                // The service keeps running to handle resets, so its task ends only if startup fails.
                var startup = host.Services.GetServices<IHostedService>().OfType<DemoStartupService>().Single().ExecuteTask!;
                var database = host.Services.GetRequiredService<DemoDatabase>();
                SpinWait.SpinUntil(() => database.IsPrepared || startup.IsCompleted, TimeSpan.FromMinutes(1));
                if (!database.IsPrepared)
                {
                    startup.WaitAsync(TimeSpan.Zero).GetAwaiter().GetResult();
                }
            }

            return host;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseWebRoot(this.WebRoot);

            foreach (var (key, value) in this.settings)
            {
                if (value != null)
                {
                    builder.UseSetting(key, value);
                }
            }

            // Every host seeds eight accounts; full-strength hashing would dominate the run time.
            builder.ConfigureTestServices(services =>
                services.Configure<PasswordHasherOptions>(options => options.IterationCount = 1000));
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (Directory.Exists(this.WebRoot))
            {
                Directory.Delete(this.WebRoot, recursive: true);
            }
        }
    }
}
