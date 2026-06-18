namespace BeautyBooking.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Salons;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class SalonsServiceTests : BaseServiceTests
    {
        private ISalonsService Service => this.ServiceProvider.GetRequiredService<ISalonsService>();

        /*
        TODO: Task<IEnumerable<T>> GetAllAsync<T>();

        TODO: Task<IEnumerable<T>> GetAllWithSortingFilteringAndPagingAsync<T>(
            string searchString,
            int? sortId,
            int pageSize,
            int pageIndex);

        TODO: Task<T> GetByIdAsync<T>(string id);
         */

        [Fact]
        public async Task GetCountForPaginationAsyncShouldReturnCorrectCount()
        {
            await this.CreateSalonAsync(Guid.NewGuid().ToString());
            await this.CreateSalonAsync(Guid.NewGuid().ToString());
            await this.CreateSalonAsync(Guid.NewGuid().ToString());

            var actual = await this.Service.GetCountForPaginationAsync(" ", 0);
            Assert.Equal(0, actual);
        }

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();
            await this.CreateSalonAsync(newGuidId);

            var name = new NLipsum.Core.Sentence().ToString()!;
            var city = "North Vancouver";
            var address = new NLipsum.Core.Sentence().ToString()!;
            var imageUrl = new NLipsum.Core.Word().ToString()!;

            await this.Service.AddAsync(name, city, address, imageUrl);

            var salonsCount = await this.DbContext.Salons.CountAsync();
            Assert.Equal(2, salonsCount);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();

            var salon = await this.CreateSalonAsync(newGuidId);

            await this.Service.DeleteAsync(salon.Id);

            var salonsCount = this.DbContext.Salons.Where(x => !x.IsDeleted).ToArray().Count();
            var deletedSalon = await this.DbContext.Salons.FirstOrDefaultAsync(x => x.Id == salon.Id);
            Assert.Equal(0, salonsCount);
            Assert.Null(deletedSalon);
        }

        [Fact]
        public async Task RateSalonAsyncShouldGiveCorrectRating()
        {
            var newGuidId = Guid.NewGuid().ToString();
            var salon = await this.CreateSalonAsync(newGuidId);

            var rateValue = 4;
            await this.Service.RateSalonAsync(newGuidId, rateValue);

            var expected = rateValue;
            var actual = salon.Rating;

            Assert.Equal(expected, actual);
        }

        private async Task<Salon> CreateSalonAsync(string newGuidId)
        {
            var salon = new Salon
            {
                Id = newGuidId,
                Name = new NLipsum.Core.Sentence().ToString()!,
                City = "North Vancouver",
                Address = new NLipsum.Core.Sentence().ToString()!,
                ImageUrl = new NLipsum.Core.Word().ToString()!,
                Rating = 4,
                RatersCount = 1,
            };

            await this.DbContext.Salons.AddAsync(salon);
            await this.DbContext.SaveChangesAsync();
            this.DbContext.Entry<Salon>(salon).State = EntityState.Detached;
            return salon;
        }
    }
}
