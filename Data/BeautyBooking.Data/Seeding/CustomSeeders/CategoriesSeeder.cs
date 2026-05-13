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
                        Name = "Classic Manicure",
                        Description = "A timeless treatment that keeps your nails perfectly shaped, buffed, and polished. Our classic manicure includes cuticle care, nail shaping, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish.",
                        ImageUrl = GlobalConstants.Images.Nails,
                    },
                    new Category // Id = 2
                    {
                        Name = "Gel Polish Manicure",
                        Description = "Long-lasting colour that stays chip-free for up to three weeks. Our gel manicure uses professional-grade gel polish cured under UV light, giving you a high-gloss, durable finish that looks freshly done day after day.",
                        ImageUrl = GlobalConstants.Images.Nails1,
                    },
                    new Category // Id = 3
                    {
                        Name = "Signature Charley Nail Art",
                        Description = "Express yourself with Charley's signature nail art designs. From delicate florals and geometric patterns to custom freehand artwork, our talented artists create one-of-a-kind looks tailored to your style.",
                        ImageUrl = GlobalConstants.Images.Nails2,
                    },
                    new Category // Id = 4
                    {
                        Name = "Pedicure",
                        Description = "Treat your feet to the care they deserve. Our pedicure service includes a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and a polish of your choice.",
                        ImageUrl = GlobalConstants.Images.Nails3,
                    },
                    new Category // Id = 5
                    {
                        Name = "Gel Removal & Refresh",
                        Description = "Safe, damage-free removal of existing gel or acrylic product followed by a conditioning treatment to restore nail health. Finish with a fresh coat of your favourite colour or keep it natural.",
                        ImageUrl = GlobalConstants.Images.Nails,
                    },
                    new Category // Id = 6
                    {
                        Name = "Nail Extensions",
                        Description = "Add length and strength with our professional nail extension service. Choose from acrylic, hard gel, or BIAB (builder in a bottle) extensions, sculpted and shaped to your preferred length and style.",
                        ImageUrl = GlobalConstants.Images.Nails1,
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
