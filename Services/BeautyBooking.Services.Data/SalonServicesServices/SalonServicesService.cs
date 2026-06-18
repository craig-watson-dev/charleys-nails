namespace BeautyBooking.Services.Data.SalonServicesServices
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Home;
    using BeautyBooking.Web.ViewModels.SalonServices;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for the many-to-many relationship between salons and services.
    /// </summary>
    public class SalonServicesService : ISalonServicesService
    {
        private readonly IDeletableEntityRepository<SalonService> salonServicesRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="SalonServicesService"/>.
        /// </summary>
        /// <param name="salonServicesRepository">The repository used to access salon-service join data.</param>
        public SalonServicesService(IDeletableEntityRepository<SalonService> salonServicesRepository)
        {
            this.salonServicesRepository = salonServicesRepository;
        }

        /// <inheritdoc/>
        public async Task<SalonServiceSimpleViewModel> GetByIdAsync(string salonId, int serviceId)
        {
            return await SalonServiceMapper.ProjectToSimpleViewModels(
                this.salonServicesRepository
                    .All()
                    .Where(x => x.SalonId == salonId && x.ServiceId == serviceId))
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<SalonServiceDetailsViewModel> GetByIdAsDetailsAsync(string salonId, int serviceId)
        {
            return await SalonServiceMapper.ProjectToDetailsViewModels(
                this.salonServicesRepository
                    .All()
                    .Where(x => x.SalonId == salonId && x.ServiceId == serviceId))
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task AddAsync(string salonId, IEnumerable<int> servicesIds)
        {
            foreach (var serviceId in servicesIds)
            {
                await this.salonServicesRepository.AddAsync(new SalonService
                {
                    SalonId = salonId,
                    ServiceId = serviceId,
                    Available = true,
                });
            }

            await this.salonServicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task AddAsync(IEnumerable<string> salonsIds, int serviceId)
        {
            foreach (var salonId in salonsIds)
            {
                await this.salonServicesRepository.AddAsync(new SalonService
                {
                    SalonId = salonId,
                    ServiceId = serviceId,
                    Available = true,
                });
            }

            await this.salonServicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<IndexServiceViewModel>> GetAvailableServicesAsync() =>
            await this.salonServicesRepository.All()
                .Where(x => x.Available)
                .OrderBy(x => x.ServiceId)
                .Select(x => new IndexServiceViewModel
                {
                    SalonId = x.SalonId,
                    ServiceId = x.ServiceId,
                    Name = x.Service.Name,
                    Description = x.Service.Description,
                    ImageUrl = x.Service.ImageUrl,
                })
                .ToListAsync();

        /// <inheritdoc/>
        public async Task UpdatePriceAsync(string salonId, int serviceId, decimal price)
        {
            var salonService = await this.salonServicesRepository
                .All()
                .Where(x => x.SalonId == salonId && x.ServiceId == serviceId)
                .FirstOrDefaultAsync();
            if (salonService is null)
            {
                throw new InvalidOperationException($"Salon service with salon id '{salonId}' and service id '{serviceId}' was not found.");
            }

            salonService.Price = price;

            await this.salonServicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task ChangeAvailableStatusAsync(string salonId, int serviceId)
        {
            var salonService =
                await this.salonServicesRepository
                .All()
                .Where(x => x.SalonId == salonId
                            && x.ServiceId == serviceId)
                .FirstOrDefaultAsync();
            if (salonService is null)
            {
                throw new InvalidOperationException($"Salon service with salon id '{salonId}' and service id '{serviceId}' was not found.");
            }

            salonService.Available = !salonService.Available;

            await this.salonServicesRepository.SaveChangesAsync();
        }
    }
}
