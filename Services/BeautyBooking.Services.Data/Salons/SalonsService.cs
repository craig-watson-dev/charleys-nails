namespace BeautyBooking.Services.Data.Salons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Salons;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for salons.
    /// </summary>
    public class SalonsService : ISalonsService
    {
        private readonly IDeletableEntityRepository<Salon> salonsRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="SalonsService"/>.
        /// </summary>
        /// <param name="salonsRepository">The repository used to access salon data.</param>
        public SalonsService(IDeletableEntityRepository<Salon> salonsRepository)
        {
            this.salonsRepository = salonsRepository;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonViewModel>> GetAllAsync() =>
            await SalonMapper.ProjectToViewModels(
                this.salonsRepository.All().OrderBy(x => x.Name)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonSimpleViewModel>> GetAllSimpleAsync() =>
            await SalonMapper.ProjectToSimpleViewModels(
                this.salonsRepository.All().OrderBy(x => x.Name)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonViewModel>> GetAllWithSortingFilteringAndPagingAsync(
            string searchString,
            int? sortId,
            int pageSize,
            int pageIndex)
        {
            IQueryable<Salon> query =
                this.salonsRepository
                .AllAsNoTracking()
                .OrderBy(x => x.Name);

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query
                    .Where(x => x.Name.ToLower()
                                .Contains(searchString.ToLower()));
            }

            if (sortId != null)
            {
                query = query
                    .Where(x => x.CategoryId == sortId);
            }

            return await SalonMapper.ProjectToViewModels(
                query.Skip((pageIndex - 1) * pageSize).Take(pageSize)).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> GetCountForPaginationAsync(string searchString, int? sortId)
        {
            IQueryable<Salon> query =
                this.salonsRepository
                .AllAsNoTracking()
                .OrderBy(x => x.Name);

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query
                    .Where(x => x.Name.ToLower()
                                .Contains(searchString.ToLower()));
            }

            if (sortId != null)
            {
                query = query
                    .Where(x => x.CategoryId == sortId);
            }

            return await query.CountAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> GetAllIdsByCategoryAsync(int categoryId)
        {
            var salonsIds =
                await this.salonsRepository
                .All()
                .Where(x => x.CategoryId == categoryId)
                .Select(x => x.Id)
                .ToListAsync();
            return salonsIds;
        }

        /// <inheritdoc/>
        public async Task<SalonWithServicesViewModel> GetByIdAsync(string id) =>
            await SalonMapper.ProjectToWithServicesViewModels(
                this.salonsRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public Task<string?> GetSingleIdAsync() =>
            this.salonsRepository.All().Select(x => x.Id).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<string> AddAsync(string name, int cityId, string address, string imageUrl)
        {
            var salon = new Salon
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                CityId = cityId,
                Address = address,
                ImageUrl = imageUrl,
                Rating = 0,
                RatersCount = 0,
            };

            await this.salonsRepository.AddAsync(salon);
            await this.salonsRepository.SaveChangesAsync();
            return salon.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(string id)
        {
            var salon =
                await this.salonsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            this.salonsRepository.Delete(salon);
            await this.salonsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task RateSalonAsync(string id, int rateValue)
        {
            var salon =
                await this.salonsRepository
                .All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            var oldRating = salon.Rating;
            var oldRatersCount = salon.RatersCount;

            var newRatersCount = oldRatersCount + 1;
            var newRating = (oldRating + rateValue) / newRatersCount;

            salon.Rating = newRating;
            salon.RatersCount = newRatersCount;

            await this.salonsRepository.SaveChangesAsync();
        }
    }
}