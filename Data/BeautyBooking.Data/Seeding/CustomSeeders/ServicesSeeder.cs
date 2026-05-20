namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;

    public class ServicesSeeder : ISeeder
    {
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
                        Name = "Manicure",
                        Description = "Shape, buff, cuticle care, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish. The perfect treatment to keep your nails looking their best.",
                        CategoryId = 1,
                        DurationMinutes = 30,
                        ImageUrl = "/Images/Hero/hero1600-manicure.jpg",
                    },
                    new Service
                    {
                        Name = "Gel Manicure",
                        Description = "Professional-grade gel polish cured under UV light for a high-gloss, chip-free finish that lasts up to three weeks. Includes nail shaping, cuticle care, and colour of your choice.",
                        CategoryId = 2,
                        DurationMinutes = 45,
                        ImageUrl = "/Images/Hero/hero1600-gel.jpg",
                    },
                    new Service
                    {
                        Name = "Pedicure",
                        Description = "Treat your feet to the care they deserve with a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and a polish of your choice.",
                        CategoryId = 3,
                        DurationMinutes = 60,
                        ImageUrl = "/Images/Hero/hero1600-pedicure.jpg",
                    },
                    new Service
                    {
                        Name = "Gel Pedicure",
                        Description = "All the benefits of our classic pedicure paired with professional-grade gel polish cured under UV light. Enjoy a chip-free, high-gloss finish on your toes that lasts up to three weeks.",
                        CategoryId = 4,
                        DurationMinutes = 90,
                        ImageUrl = "/Images/Hero/hero1600-pedicure.jpg",
                    },
                };

            // Need them in particular order
            foreach (var service in services)
            {
                await dbContext.AddAsync(service);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
