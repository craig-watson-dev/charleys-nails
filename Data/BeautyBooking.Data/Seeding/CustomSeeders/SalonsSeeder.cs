namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;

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

            var salons = new Salon[]
                {
                    new Salon
                    {
                        Id = "seeded" + Guid.NewGuid().ToString(),
                        Name = "Charley's Nails Studio",
                        CategoryId = 1,
                        CityId = 1,
                        Address = "123 Main Street",
                        ImageUrl = "/Images/Hero/hero1600-nailArtSignature3.jpg",
                        Rating = 0.0,
                        RatersCount = 0,
                    },
                };

            await dbContext.AddRangeAsync(salons);
        }
    }
}
