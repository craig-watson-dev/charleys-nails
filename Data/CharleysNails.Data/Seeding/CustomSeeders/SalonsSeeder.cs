// Data/CharleysNails.Data/Seeding/CustomSeeders/SalonsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.CustomSeeders.Common;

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
                    Address = "123 Example Street, V7L 0A1",
                    City = "North Vancouver",
                    ContactEmail = "hello@example.com",
                    ImageUrl = GlobalConstants.Images.Nails4,
                    Name = GlobalConstants.SystemName,
                    Phone = "604-555-0100",
                },
            };

            await dbContext.Salons.AddRangeAsync(salons);
        }
    }
}
