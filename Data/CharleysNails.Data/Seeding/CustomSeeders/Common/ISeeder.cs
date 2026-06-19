namespace CharleysNails.Data.Seeding.CustomSeeders.Common
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// Contract for a database seeder that populates initial or required data.
    /// </summary>
    public interface ISeeder
    {
        /// <summary>
        /// Seeds data into the database if it does not already exist.
        /// </summary>
        /// <param name="dbContext">The application database context.</param>
        /// <param name="serviceProvider">The DI service provider for resolving dependencies such as UserManager.</param>
        Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider);
    }
}
