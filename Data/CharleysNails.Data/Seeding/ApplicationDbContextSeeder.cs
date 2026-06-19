// Data/CharleysNails.Data/Seeding/ApplicationDbContextSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Data.Seeding.CustomSeeders;
    using CharleysNails.Data.Seeding.CustomSeeders.Common;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Orchestrates the full application seed pipeline by running all registered
    /// <see cref="ISeeder"/> implementations in sequence.
    /// </summary>
    public class ApplicationDbContextSeeder : ISeeder
    {
        /// <summary>
        /// Runs all application seeders, saves changes after each seeder,
        /// and logs seeding progress.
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

            var seeders = new List<ISeeder>
            {
                new RolesSeeder(),
                new AccountsSeeder(),

                new AppointmentStatusesSeeder(),

                new ServicesSeeder(),
                new SalonsSeeder(),

                new AppointmentsSeeder(),
                new AppointmentRatingsSeeder(),

                new BlogPostsSeeder(),
            };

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
