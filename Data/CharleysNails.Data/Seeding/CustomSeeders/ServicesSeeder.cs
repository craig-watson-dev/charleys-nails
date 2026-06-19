// Data/CharleysNails.Data/Seeding/CustomSeeders/ServicesSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.CustomSeeders.Common;

    /// <summary>
    /// Seeds the default nail services available in the application.
    /// </summary>
    public class ServicesSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Services.Any())
            {
                return;
            }

            var services = new Service[]
            {
                new Service
                {
                    AverageRating = 0.00m,
                    Description = "Shape, buff, cuticle care, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish. The perfect treatment to keep your nails looking their best.",
                    DurationMinutes = 30,
                    ImageUrl = GlobalConstants.Images.Nails2,
                    Name = "Manicure",
                    ReviewCount = 0,
                },
                new Service
                {
                    AverageRating = 0.00m,
                    Description = "Professional-grade gel polish cured under UV light for a high-gloss, chip-free finish that lasts up to three weeks. Includes nail shaping, cuticle care, and colour of your choice.",
                    DurationMinutes = 45,
                    ImageUrl = GlobalConstants.Images.Nails,
                    Name = "Gel Manicure",
                    ReviewCount = 0,
                },
                new Service
                {
                    AverageRating = 0.00m,
                    Description = "Treat your feet to the care they deserve with a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and a polish of your choice.",
                    DurationMinutes = 60,
                    ImageUrl = GlobalConstants.Images.Nails5,
                    Name = "Pedicure",
                    ReviewCount = 0,
                },
                new Service
                {
                    AverageRating = 0.00m,
                    Description = "All the benefits of our classic pedicure paired with professional-grade gel polish cured under UV light. Enjoy a chip-free, high-gloss finish that lasts up to three weeks.",
                    DurationMinutes = 90,
                    ImageUrl = "/Images/Card/card1200-gelPedicure.jpeg",
                    Name = "Gel Pedicure",
                    ReviewCount = 0,
                },
            };

            await dbContext.Services.AddRangeAsync(services);
        }
    }
}
