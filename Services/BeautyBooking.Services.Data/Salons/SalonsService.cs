namespace BeautyBooking.Services.Data.Salons
{
    // BeautyBooking.Services.Data.Salons.SalonsService.cs//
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
        public async Task<IEnumerable<SalonViewModel>> GetAllByUserAsync(string userId) =>
            await SalonMapper.ProjectToViewModels(
                this.salonsRepository.AllAsNoTracking()
                    .Where(x => x.OwnerId == userId)).ToListAsync();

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

            return await query.CountAsync();
        }

        /// <inheritdoc/>
        public async Task<SalonWithServicesViewModel> GetByIdAsync(string id) =>
            await SalonMapper.ProjectToWithServicesViewModels(
                this.salonsRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public Task<string?> GetSingleIdAsync() =>
            this.salonsRepository.All().Select(x => x.Id).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<string> AddAsync(string name, string city, string address, string imageUrl, string phone = null, string contactEmail = null)
        {
            var salon = new Salon
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                City = city,
                Address = address,
                ImageUrl = imageUrl,
                Phone = phone,
                ContactEmail = contactEmail,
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
            if (salon is null)
            {
                throw new InvalidOperationException($"Salon with id '{id}' was not found.");
            }

            this.salonsRepository.Delete(salon);
            await this.salonsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> IsOwnedByAsync(string id, string ownerId) =>
            await this.salonsRepository.AllAsNoTracking()
                .Where(x => x.Id == id && x.OwnerId == ownerId)
                .AnyAsync();

        public async Task<BeautyBooking.Web.ViewModels.Salons.SalonEditModel> GetByIdForEditAsync(string id) =>
            await this.salonsRepository.AllAsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new BeautyBooking.Web.ViewModels.Salons.SalonEditModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    City = x.City,
                    Address = x.Address,
                    Phone = x.Phone,
                    ContactEmail = x.ContactEmail,
                    ImageUrl = x.ImageUrl,
                })
                .FirstOrDefaultAsync();

        public async Task UpdateAsync(string id, string name, string city, string address, string phone, string contactEmail, string imageUrl = null)
        {
            var salon = await this.salonsRepository.All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (salon is null)
            {
                throw new InvalidOperationException($"Salon with id '{id}' was not found.");
            }

            salon.Name = name;
            salon.City = city;
            salon.Address = address;
            salon.Phone = phone;
            salon.ContactEmail = contactEmail;
            if (imageUrl != null)
            {
                salon.ImageUrl = imageUrl;
            }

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
            if (salon is null)
            {
                throw new InvalidOperationException($"Salon with id '{id}' was not found.");
            }

            var oldRating = salon.Rating;
            var oldRatersCount = salon.RatersCount;

            var newRatersCount = oldRatersCount + 1;
            var newRating = (oldRating * oldRatersCount + rateValue) / newRatersCount;

            salon.Rating = newRating;
            salon.RatersCount = newRatersCount;

            await this.salonsRepository.SaveChangesAsync();
        }
    }
}