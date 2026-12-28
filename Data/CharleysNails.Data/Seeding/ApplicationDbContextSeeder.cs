// Data/CharleysNails.Data/Seeding/ApplicationDbContextSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Data.Seeding.Common;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Orchestrates the application seed pipeline. Reference data the app needs in order to
    /// run (roles, appointment statuses, services, the salon) is always seeded; demo data
    /// (a custom role, accounts, appointments, ratings, blog posts) only when <c>includeDemoData</c> is set.
    /// </summary>
    public class ApplicationDbContextSeeder : ISeeder
    {
        private readonly bool includeDemoData;
        private readonly bool demoMode;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContextSeeder"/> class.
        /// </summary>
        /// <param name="includeDemoData">
        /// Whether to seed demo data as well as reference data. Pass true only in Development
        /// or demo mode.
        /// </param>
        /// <param name="demoMode">Whether the site is a public demo; see <see cref="AccountsSeeder"/>.</param>
        public ApplicationDbContextSeeder(bool includeDemoData, bool demoMode = false)
        {
            this.includeDemoData = includeDemoData;
            this.demoMode = demoMode;
        }

        /// <summary>
        /// Runs the reference seeders (and the demo seeders when enabled), saves changes
        /// after each seeder, and logs seeding progress.
        /// </summary>
        /// <param name="dbContext">The application database context.</param>
        /// <param name="serviceProvider">The dependency injection service provider.</param>
        /// <returns>A task that represents the asynchronous seeding operation.</returns>
        public async Task SeedAsync(
            ApplicationDbContext dbContext,
            IServiceProvider serviceProvider)
        {
            if (dbContext == null)
            {
                throw new ArgumentNullException(nameof(dbContext));
            }

            if (serviceProvider == null)
            {
                throw new ArgumentNullException(nameof(serviceProvider));
            }

            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();

            var logger = loggerFactory.CreateLogger<ApplicationDbContextSeeder>();

            // Reference data: required in every environment.
            var seeders = new List<ISeeder>
            {
                new RolesSeeder(),
                new AppointmentStatusesSeeder(),
                new ServicesSeeder(),
                new SalonsSeeder(),
            };

            // Demo data: Development and demo mode only. Runs after the reference data it depends on.
            if (this.includeDemoData)
            {
                seeders.AddRange(new ISeeder[]
                {
                    new CustomRolesSeeder(),
                    new AccountsSeeder(this.demoMode),
                    new AppointmentsSeeder(),
                    new AppointmentRatingsSeeder(),
                    new BlogPostsSeeder(),
                });
            }

            foreach (var seeder in seeders)
            {
                await seeder.SeedAsync(dbContext, serviceProvider);

                await dbContext.SaveChangesAsync();

                logger.LogInformation(
                    "Seeder {SeederName} completed successfully.",
                    seeder.GetType().Name);
            }
        }
    }
}
