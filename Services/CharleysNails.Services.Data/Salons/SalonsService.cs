// Services/CharleysNails.Services.Data/Salons/SalonsService.cs
namespace CharleysNails.Services.Data.Salons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.Salons;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data operations for salons.
    /// </summary>
    public class SalonsService : ISalonsService
    {
        private readonly IDeletableEntityRepository<Salon> salonsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="SalonsService"/> class.
        /// </summary>
        /// <param name="salonsRepository">
        /// The salons repository.
        /// </param>
        public SalonsService(IDeletableEntityRepository<Salon> salonsRepository)
        {
            this.salonsRepository = salonsRepository;
        }

        /// <inheritdoc/>
        public async Task<int> AddAsync(
            string name,
            string city,
            string address,
            string imageUrl,
            string phone = "",
            string contactEmail = "")
        {
            var salon = new Salon
            {
                Address = address,
                City = city,
                ContactEmail = contactEmail,
                ImageUrl = imageUrl,
                Name = name,
                Phone = phone,
            };

            await this.salonsRepository.AddAsync(salon);
            await this.salonsRepository.SaveChangesAsync();

            return salon.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var salon = await this.salonsRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (salon == null)
            {
                throw new InvalidOperationException(
                    $"Salon with id '{id}' was not found.");
            }

            this.salonsRepository.Delete(salon);

            await this.salonsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonViewModel>> GetAllAsync()
            => await SalonMapper
                .ProjectToViewModels(
                    this.salonsRepository
                        .AllAsNoTracking()
                        .OrderBy(x => x.Name))
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonSimpleViewModel>> GetAllSimpleAsync()
            => await SalonMapper
                .ProjectToSimpleViewModels(
                    this.salonsRepository
                        .AllAsNoTracking()
                        .OrderBy(x => x.Name))
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<SalonViewModel>>
            GetAllWithSortingFilteringAndPagingAsync(
                string searchString,
                int? sortId,
                int pageSize,
                int pageIndex)
        {
            var query = this.salonsRepository
                .AllAsNoTracking()
                .OrderBy(x => x.Name)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var normalizedSearch = searchString.ToLowerInvariant();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(normalizedSearch));
            }

            if (sortId.HasValue)
            {
                query = query.Where(x => x.Id == sortId.Value);
            }

            return await SalonMapper
                .ProjectToViewModels(
                    query
                        .Skip((pageIndex - 1) * pageSize)
                        .Take(pageSize))
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<SalonWithServicesViewModel?> GetByIdAsync(int id)
            => await SalonMapper
                .ProjectToWithServicesViewModels(
                    this.salonsRepository
                        .AllAsNoTracking()
                        .Where(x => x.Id == id))
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<SalonEditModel?> GetByIdForEditAsync(int id)
            => await this.salonsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new SalonEditModel
                {
                    Address = x.Address,
                    City = x.City,
                    ContactEmail = x.ContactEmail,
                    Id = x.Id,
                    ImageUrl = x.ImageUrl,
                    Name = x.Name,
                    Phone = x.Phone,
                })
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<int> GetCountForPaginationAsync(
            string searchString,
            int? sortId)
        {
            var query = this.salonsRepository
                .AllAsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var normalizedSearch = searchString.ToLowerInvariant();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(normalizedSearch));
            }

            if (sortId.HasValue)
            {
                query = query.Where(x => x.Id == sortId.Value);
            }

            return await query.CountAsync();
        }

        /// <inheritdoc/>
        public Task<int?> GetSingleIdAsync()
            => this.salonsRepository
                .AllAsNoTracking()
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task UpdateAsync(
            int id,
            string name,
            string city,
            string address,
            string phone,
            string contactEmail,
            string? imageUrl = null)
        {
            var salon = await this.salonsRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (salon == null)
            {
                throw new InvalidOperationException(
                    $"Salon with id '{id}' was not found.");
            }

            salon.Address = address;
            salon.City = city;
            salon.ContactEmail = contactEmail;
            salon.Name = name;
            salon.Phone = phone;

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                salon.ImageUrl = imageUrl;
            }

            await this.salonsRepository.SaveChangesAsync();
        }
    }
}
