namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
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

            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var managerEmail = config["SeedAccounts:ManagerEmail"] ?? throw new InvalidOperationException("SeedAccounts:ManagerEmail is not configured.");

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var manager = await userManager.FindByEmailAsync(managerEmail);

            if (manager == null)
            {
                throw new InvalidOperationException(
                    "SalonsSeeder: manager account not found — AccountsSeeder must run first.");
            }

            var salons = new Salon[]
                {
                    new Salon
                    {
                        Id = GlobalConstants.SeededDataCounts.SeededSalonIdPrefix + Guid.NewGuid().ToString(),
                        Name = "Charley's Nails",
                        CityId = 1,
                        Address = "123 Example Street, V7L 0A1",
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
