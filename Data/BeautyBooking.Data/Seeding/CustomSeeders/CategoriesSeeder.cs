namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;

    public class CategoriesSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Categories.Any())
            {
                return;
            }

            var categories = new Category[]
                {
                    new Category // Id = 1
                    {
                        Name = "Manicure",
                        Description = "A timeless treatment that keeps your nails perfectly shaped, buffed, and polished. Includes cuticle care, nail shaping, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish.",
                        ImageUrl = "/Images/Hero/hero1600-manicure.jpg",
                    },
                    new Category // Id = 2
                    {
                        Name = "Gel Manicure",
                        Description = "Long-lasting colour that stays chip-free for up to three weeks. Professional-grade gel polish cured under UV light, giving you a high-gloss, durable finish that looks freshly done day after day.",
                        ImageUrl = "/Images/Hero/hero1600-gel.jpg",
                    },
                    new Category // Id = 3
                    {
                        Name = "Pedicure",
                        Description = "Treat your feet to the care they deserve. Includes a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and your choice of polish. Leave feeling completely pampered.",
                        ImageUrl = "/Images/Hero/hero1600-pedicure.jpg",
                    },
                    new Category // Id = 4
                    {
                        Name = "Gel Pedicure",
                        Description = "All the benefits of our classic pedicure paired with professional-grade gel polish cured under UV light. Enjoy a chip-free, high-gloss finish on your toes that lasts up to three weeks.",
                        ImageUrl = "/Images/Hero/hero1600-pedicure.jpg",
                    },
                };

            // Need them in particular order
            foreach (var category in categories)
            {
                await dbContext.AddAsync(category);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
