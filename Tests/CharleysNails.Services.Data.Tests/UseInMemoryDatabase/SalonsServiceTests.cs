// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/SalonsServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Salons;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Tests salon service behavior using EF InMemory.
    /// </summary>
    public class SalonsServiceTests : BaseServiceTests
    {
        private ISalonsService Service =>
            this.ServiceProvider.GetRequiredService<ISalonsService>();

        /*
         * These tests verify salon pagination/count behavior.
         */

        [Fact]
        public async Task GetCountForPaginationAsyncShouldReturnCorrectCount()
        {
            await this.CreateSalonAsync();
            await this.CreateSalonAsync();
            await this.CreateSalonAsync();

            var expected = await this.DbContext.Salons
                .Where(x => !x.IsDeleted)
                .CountAsync();

            var actual = await this.Service.GetCountForPaginationAsync(null, 0);

            Assert.Equal(expected, actual);
        }

        /*
         * These tests verify salon command operations.
         */

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            await this.CreateSalonAsync();

            var name = "Luxury Nails";
            var city = "North Vancouver";
            var address = "123 Lonsdale Avenue";
            var imageUrl = "/images/salons/luxury-nails.jpg";

            await this.Service.AddAsync(
                name,
                city,
                address,
                imageUrl);

            var salonsCount = await this.DbContext.Salons.CountAsync();

            Assert.Equal(2, salonsCount);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var salon = await this.CreateSalonAsync();

            await this.Service.DeleteAsync(salon.Id);

            var activeSalonsCount = await this.DbContext.Salons
                .Where(x => !x.IsDeleted)
                .CountAsync();

            var deletedSalon = await this.DbContext.Salons
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == salon.Id);

            Assert.Equal(0, activeSalonsCount);
            Assert.NotNull(deletedSalon);
            Assert.True(deletedSalon.IsDeleted);
        }

        /*
         * Test helper for creating valid salon entities.
         */

        private async Task<Salon> CreateSalonAsync()
        {
            var salon = new Salon
            {
                Name = "Test Salon",
                City = "North Vancouver",
                Address = "123 Test Street",
                Phone = "604-555-1234",
                ContactEmail = "contact@testsalon.com",
                ImageUrl = "/images/salons/test-salon.jpg",
            };

            await this.DbContext.Salons.AddAsync(salon);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(salon).State = EntityState.Detached;

            return salon;
        }
    }
}
