// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/ServicesServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Services;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Tests service catalog behavior using EF InMemory.
    /// </summary>
    public class ServicesServiceTests : BaseServiceTests
    {
        private IServicesService Service =>
            this.ServiceProvider.GetRequiredService<IServicesService>();

        /*
         * These tests verify service catalog command operations.
         * Services represent the treatments that customers can book.
         */

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            await this.CreateServiceAsync();

            var name = "Gel Manicure";
            var description = "A long-lasting gel manicure service.";
            var price = 25.00m;
            var durationMinutes = 60;
            string? imageUrl = "/images/services/gel-manicure.jpg";

            await this.Service.AddAsync(
                name,
                description,
                price,
                durationMinutes,
                imageUrl);

            var servicesCount = await this.DbContext.Services.CountAsync();

            Assert.Equal(2, servicesCount);

            var addedService = await this.DbContext.Services
                .FirstOrDefaultAsync(x => x.Name == name);

            Assert.NotNull(addedService);
            Assert.Equal(price, addedService.Price);
        }

        [Fact]
        public async Task AddAsyncShouldMakeTheNewServiceAvailable()
        {
            var id = await this.Service.AddAsync(
                "Gel Manicure",
                "A long-lasting gel manicure service.",
                25.00m,
                60,
                "/images/services/gel-manicure.jpg");

            var addedService = await this.DbContext.Services
                .FirstOrDefaultAsync(x => x.Id == id);

            Assert.NotNull(addedService);
            Assert.True(addedService.IsAvailable);

            // The public catalogue only lists available services, so it must include the new one.
            var available = await this.Service.GetAllAvailableAsync();
            Assert.Contains(available, x => x.ServiceId == id);
        }

        [Fact]
        public async Task ChangeAvailabilityAsyncShouldToggleAvailability()
        {
            var service = await this.CreateServiceAsync();

            await this.Service.ChangeAvailabilityAsync(service.Id);

            var toggledOnService = await this.DbContext.Services
                .FirstOrDefaultAsync(x => x.Id == service.Id);

            Assert.NotNull(toggledOnService);
            Assert.True(toggledOnService.IsAvailable);

            await this.Service.ChangeAvailabilityAsync(service.Id);

            var toggledOffService = await this.DbContext.Services
                .FirstOrDefaultAsync(x => x.Id == service.Id);

            Assert.NotNull(toggledOffService);
            Assert.False(toggledOffService.IsAvailable);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var service = await this.CreateServiceAsync();

            await this.Service.DeleteAsync(service.Id);

            var activeServicesCount = await this.DbContext.Services
                .Where(x => !x.IsDeleted)
                .CountAsync();

            var deletedService = await this.DbContext.Services
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == service.Id);

            Assert.Equal(0, activeServicesCount);
            Assert.NotNull(deletedService);
            Assert.True(deletedService.IsDeleted);
        }

        [Fact]
        public async Task UpdateAsyncShouldUpdatePriceCorrectly()
        {
            var service = await this.CreateServiceAsync();

            var name = "Updated Service";
            var description = "An updated test service description.";
            var price = 49.99m;
            var durationMinutes = 45;

            await this.Service.UpdateAsync(
                service.Id,
                name,
                description,
                price,
                durationMinutes);

            var updatedService = await this.DbContext.Services
                .FirstOrDefaultAsync(x => x.Id == service.Id);

            Assert.NotNull(updatedService);
            Assert.Equal(price, updatedService.Price);
        }

        /*
         * Test helper for creating valid service catalog entities.
         */

        private async Task<Service> CreateServiceAsync()
        {
            var service = new Service
            {
                Name = "Test Service",
                Description = "A valid test service description.",
                DurationMinutes = 30,
                ImageUrl = "/images/services/test-service.jpg",
            };

            await this.DbContext.Services.AddAsync(service);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(service).State = EntityState.Detached;

            return service;
        }
    }
}
