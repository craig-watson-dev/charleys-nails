namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;

    /// <summary>
    /// Seeds the default nail services available in the application.
    /// </summary>
    public class ServicesSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            // Prevent duplicate seeded services.
            if (dbContext.Services.Any())
            {
                return;
            }

            // Seed the core nail services displayed throughout the application.
            var services = new Service[]
            {
                new Service
                {
                    Name = "Manicure",
                    Description = "Shape, buff, cuticle care, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish. The perfect treatment to keep your nails looking their best.",
                    DurationMinutes = 30,
                    ImageUrl = "/Images/Hero/hero1600-manicure.jpg",
                },
                new Service
                {
                    Name = "Gel Manicure",
                    Description = "Professional-grade gel polish cured under UV light for a high-gloss, chip-free finish that lasts up to three weeks. Includes nail shaping, cuticle care, and colour of your choice.",
                    DurationMinutes = 45,
                    ImageUrl = "/Images/Hero/hero1600-gel.jpg",
                },
                new Service
                {
                    Name = "Pedicure",
                    Description = "Treat your feet to the care they deserve with a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and a polish of your choice.",
                    DurationMinutes = 60,
                    ImageUrl = "/Images/Hero/hero1600-pedicure.jpg",
                },
                new Service
                {
                    Name = "Gel Pedicure",
                    Description = "All the benefits of our classic pedicure paired with professional-grade gel polish cured under UV light. Enjoy a chip-free, high-gloss finish that lasts up to three weeks.",
                    DurationMinutes = 90,
                    ImageUrl = "/Images/Card/card1200-gelPedicure.jpeg",
                },
            };

            // Services are inserted individually to preserve deterministic ordering.
            foreach (var service in services)
            {
                await dbContext.AddAsync(service);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
