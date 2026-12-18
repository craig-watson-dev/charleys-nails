// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/ServicesSeederTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Seeding;
    using Microsoft.EntityFrameworkCore;
    using Xunit;

    /// <summary>
    /// Tests the service data seeder using EF InMemory.
    /// </summary>
    public class ServicesSeederTests : BaseServiceTests
    {
        /*
         * These tests verify that the services seeder creates the expected
         * baseline service catalog and remains safe to run multiple times.
         */

        [Fact]
        public async Task SeedAsyncShouldAddExactlyFourServices()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();

            var count = await this.DbContext.Services.CountAsync();

            Assert.Equal(4, count);
        }

        [Fact]
        public async Task SeedAsyncShouldAddServicesWithCorrectNames()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();

            var names = await this.DbContext.Services
                .Select(s => s.Name)
                .OrderBy(name => name)
                .ToArrayAsync();

            Assert.Equal(
                new[] { "Gel Manicure", "Gel Pedicure", "Manicure", "Pedicure" },
                names);
        }

        [Fact]
        public async Task SeedAsyncShouldAddServicesWithCorrectDurationMinutes()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();

            var durations = await this.DbContext.Services
                .OrderBy(service => service.DurationMinutes)
                .Select(service => service.DurationMinutes)
                .ToArrayAsync();

            Assert.Equal(new[] { 30, 45, 60, 90 }, durations);
        }

        [Fact]
        public async Task SeedAsyncShouldBeIdempotent()
        {
            var seeder = new ServicesSeeder();

            await seeder.SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();
            await seeder.SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();

            var count = await this.DbContext.Services.CountAsync();

            Assert.Equal(4, count);
        }
    }
}
