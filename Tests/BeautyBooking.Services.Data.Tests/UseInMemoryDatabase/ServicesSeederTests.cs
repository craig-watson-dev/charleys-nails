namespace BeautyBooking.Services.Data.Tests.UseInMemoryDatabase
{
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Seeding;
    using Xunit;

    public class ServicesSeederTests : BaseServiceTests
    {
        [Fact]
        public async Task SeedAsyncShouldAddExactlyFourServices()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);

            Assert.Equal(4, this.DbContext.Services.Count());
        }

        [Fact]
        public async Task SeedAsyncShouldAddServicesWithCorrectNames()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);

            var names = this.DbContext.Services.Select(s => s.Name).OrderBy(n => n).ToArray();
            Assert.Equal(new[] { "Gel Manicure", "Gel Pedicure", "Manicure", "Pedicure" }, names);
        }

        [Fact]
        public async Task SeedAsyncShouldAddServicesWithCorrectDurationMinutes()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);

            var durations = this.DbContext.Services
                .OrderBy(s => s.DurationMinutes)
                .Select(s => s.DurationMinutes)
                .ToArray();
            Assert.Equal(new[] { 30, 45, 60, 90 }, durations);
        }

        [Fact]
        public async Task SeedAsyncShouldBeIdempotent()
        {
            var seeder = new ServicesSeeder();
            await seeder.SeedAsync(this.DbContext, this.ServiceProvider);
            await seeder.SeedAsync(this.DbContext, this.ServiceProvider);

            Assert.Equal(4, this.DbContext.Services.Count());
        }
    }
}
