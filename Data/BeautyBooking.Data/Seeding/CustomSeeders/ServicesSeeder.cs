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
                        Name = "Classic Manicure",
                        Description = "Shape, buff, cuticle care, a relaxing hand massage, and your choice of regular polish for a clean, elegant finish. The perfect treatment to keep your nails looking their best.",
                        CategoryId = 1,
                        ImageUrl = "~/Images/Hero/hero1600-manicure.jpg",
                    },
                    new Service
                    {
                        Name = "Gel Polish Manicure",
                        Description = "Professional-grade gel polish cured under UV light for a high-gloss, chip-free finish that lasts up to three weeks. Includes nail shaping, cuticle care, and colour of your choice.",
                        CategoryId = 2,
                        ImageUrl = "~/Images/Hero/hero1600-gel.jpg",
                    },
                    new Service
                    {
                        Name = "Signature Charley Nail Art",
                        Description = "Express yourself with Charley's signature nail art. From delicate florals and geometric patterns to custom freehand artwork, our artists create one-of-a-kind looks tailored to your style.",
                        CategoryId = 3,
                        ImageUrl = "~/Images/Hero/hero1600-nailArtSignature3.jpg",
                    },
                    new Service
                    {
                        Name = "Pedicure",
                        Description = "Treat your feet to the care they deserve with a relaxing soak, exfoliation, nail shaping, cuticle care, callus removal, a revitalising foot massage, and a polish of your choice.",
                        CategoryId = 4,
                        ImageUrl = "~/Images/Hero/hero1600-pedicure.jpg",
                    },
                    new Service
                    {
                        Name = "Gel Removal & Refresh",
                        Description = "Safe, damage-free removal of existing gel or acrylic product followed by a conditioning treatment to restore nail health. Finish with a fresh colour or keep it natural.",
                        CategoryId = 5,
                        ImageUrl = "~/Images/Hero/hero1600-gelRemoval.jpg",
                    },
                    new Service
                    {
                        Name = "Nail Extensions",
                        Description = "Add length and strength with our professional extension service. Choose from acrylic, hard gel, or BIAB extensions, sculpted and shaped to your preferred length and style.",
                        CategoryId = 6,
                        ImageUrl = "~/Images/Hero/hero1600-nailArtSignature.jpg",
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
