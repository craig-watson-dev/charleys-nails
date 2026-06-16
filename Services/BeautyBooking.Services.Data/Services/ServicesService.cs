namespace BeautyBooking.Services.Data.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Services;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for nail services.
    /// </summary>
    public class ServicesService : IServicesService
    {
        private readonly IDeletableEntityRepository<Service> servicesRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="ServicesService"/>.
        /// </summary>
        /// <param name="servicesRepository">The repository used to access service data.</param>
        public ServicesService(IDeletableEntityRepository<Service> servicesRepository)
        {
            this.servicesRepository = servicesRepository;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ServiceViewModel>> GetAllAsync() =>
            await ServiceMapper.ProjectToViewModels(
                this.servicesRepository.All()
                    .OrderBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<int>> GetAllIdsAsync() =>
            await this.servicesRepository.All()
                .OrderBy(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<int> AddAsync(string name, string description, int durationMinutes, string imageUrl)
        {
            var service = new Service
            {
                Name = name,
                Description = description,
                DurationMinutes = durationMinutes,
                ImageUrl = imageUrl,
            };
            await this.servicesRepository.AddAsync(service);
            await this.servicesRepository.SaveChangesAsync();
            return service.Id;
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(int id, string name, string description, int durationMinutes)
        {
            var service = await this.servicesRepository.All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (service is null)
            {
                throw new InvalidOperationException($"Service with id '{id}' was not found.");
            }

            service.Name = name;
            service.Description = description;
            service.DurationMinutes = durationMinutes;

            await this.servicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<ServiceInputModel> GetForEditAsync(string salonId, int serviceId)
        {
            return await this.servicesRepository.All()
                .Where(x => x.Id == serviceId)
                .Select(x => new ServiceInputModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    DurationMinutes = x.DurationMinutes,
                    ImageUrl = x.ImageUrl,
                    Price = x.Salons
                        .Where(ss => ss.SalonId == salonId)
                        .Select(ss => ss.Price)
                        .FirstOrDefault(),
                })
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateImageAsync(int id, string imageUrl)
        {
            var service = await this.servicesRepository.All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (service is null)
            {
                throw new InvalidOperationException($"Service with id '{id}' was not found.");
            }

            service.ImageUrl = imageUrl;

            await this.servicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var service =
                await this.servicesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            this.servicesRepository.Delete(service);
            await this.servicesRepository.SaveChangesAsync();
        }
    }
}