namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Orchestrates the full application seed pipeline by running all registered <see cref="ISeeder"/> implementations in order.
    /// </summary>
    public class ApplicationDbContextSeeder : ISeeder
    {
        /// <summary>
        /// Runs every seeder in sequence, saves changes after each one, and logs progress.
        /// </summary>
        /// <param name="dbContext">The application database context.</param>
        /// <param name="serviceProvider">The DI service provider.</param>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext == null)
            {
                throw new ArgumentNullException(nameof(dbContext));
            }

            if (serviceProvider == null)
            {
                throw new ArgumentNullException(nameof(serviceProvider));
            }

            var logger = serviceProvider.GetService<ILoggerFactory>().CreateLogger(typeof(ApplicationDbContextSeeder));

            var seeders = new List<ISeeder>
                          {
                              new RolesSeeder(),
                              new AccountsSeeder(),
                              new BlogPostsSeeder(),
                              new CategoriesSeeder(),
                              new ServicesSeeder(),
                              new CitiesSeeder(),
                              new SalonsSeeder(),
                              new SalonServicesSeeder(),
                              new AppointmentsSeeder(),
                          };

            foreach (var seeder in seeders)
            {
                await seeder.SeedAsync(dbContext, serviceProvider);
                await dbContext.SaveChangesAsync();
                logger.LogInformation($"Seeder {seeder.GetType().Name} done.");
            }
        }
    }
}
