namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;

    /// <summary>
    /// Seeds the salon-service join records, assigning all available nail services to each seeded salon
    /// with a default price per service category.
    /// </summary>
    public class SalonServicesSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.SalonServices.Any())
            {
                return;
            }

            var priceByCategory = new Dictionary<int, decimal>
            {
                { 1, 35m },  // Classic Manicure
                { 2, 50m },  // Gel Polish Manicure
                { 3, 65m },  // Signature Nail Art
                { 4, 40m },  // Pedicure
                { 5, 25m },  // Gel Removal
                { 6, 75m },  // Nail Extensions
            };

            var salonServices = new List<SalonService>();

            // Assign all nail services to each salon
            foreach (var salon in dbContext.Salons)
            {
                var salonId = salon.Id;

                foreach (var service in dbContext.Services)
                {
                    priceByCategory.TryGetValue(service.CategoryId, out var price);

                    salonServices.Add(new SalonService
                    {
                        SalonId = salonId,
                        ServiceId = service.Id,
                        Available = true,
                        Price = price,
                    });
                }
            }

            await dbContext.AddRangeAsync(salonServices);
        }
    }
}
