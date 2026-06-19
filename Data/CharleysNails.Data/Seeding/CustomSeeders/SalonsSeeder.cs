namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the initial salon records if none exist in the database.
    /// </summary>
    public class SalonsSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Salons.Any())
            {
                return;
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var manager = await userManager.FindByEmailAsync("manager@example.com");

            if (manager == null)
            {
                throw new InvalidOperationException(
                    $"SalonsSeeder: {GlobalConstants.SalonManagerRoleName} account not found — AccountsSeeder must run first.");
            }

            var salons = new Salon[]
                {
                    new Salon
                    {
                        Id = GlobalConstants.SeededDataCounts.SeededSalonIdPrefix + Guid.NewGuid().ToString(),
                        Name = GlobalConstants.SystemName,
                        City = "North Vancouver",
                        Address = "123 Example Street, V7L 0A1",
                        Phone = "604-555-0100",
                        ContactEmail = "hello@example.com",
                        ImageUrl = "/Images/Hero/hero1600-nailArtSignature3.jpg",
                        Rating = 0.0,
                        RatersCount = 0,
                        OwnerId = manager.Id,
                    },
                };

            await dbContext.AddRangeAsync(salons);
        }
    }
}
