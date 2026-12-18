// Services/CharleysNails.Services.Data/Services/ServicesService.cs
namespace CharleysNails.Services.Data.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.Home;
    using CharleysNails.Web.ViewModels.SalonServices;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data operations for nail services.
    /// </summary>
    public class ServicesService : IServicesService
    {
        private readonly IDeletableEntityRepository<Service> servicesRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicesService"/> class.
        /// </summary>
        /// <param name="servicesRepository">
        /// The services repository.
        /// </param>
        public ServicesService(
            IDeletableEntityRepository<Service> servicesRepository)
        {
            this.servicesRepository = servicesRepository;
        }

        /// <inheritdoc/>
        public async Task<int> AddAsync(
            string name,
            string description,
            decimal price,
            int durationMinutes,
            string imageUrl)
        {
            var service = new Service
            {
                Description = description,
                DurationMinutes = durationMinutes,
                ImageUrl = imageUrl,

                // New services are bookable straight away; staff can switch one off
                // from the services page. Without this the flag defaults to false and
                // the service is silently hidden from customers.
                IsAvailable = true,
                Name = name,
                Price = price,
            };

            await this.servicesRepository.AddAsync(service);
            await this.servicesRepository.SaveChangesAsync();

            return service.Id;
        }

        /// <inheritdoc/>
        public async Task ChangeAvailabilityAsync(int id)
        {
            var service = await this.servicesRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service with id '{id}' was not found.");
            }

            service.IsAvailable = !service.IsAvailable;

            await this.servicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var service = await this.servicesRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service with id '{id}' was not found.");
            }

            this.servicesRepository.Delete(service);

            await this.servicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<int>> GetAllIdsAsync()
            => await this.servicesRepository
                .AllAsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<StaffServiceViewModel>> GetAllForStaffAsync()
            => await ServiceMapper.ProjectToStaffViewModels(
                    this.servicesRepository
                        .AllAsNoTracking()
                        .OrderBy(x => x.Name))
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<StaffServiceViewModel>> GetAllAvailableAsync()
            => await ServiceMapper.ProjectToStaffViewModels(
                    this.servicesRepository
                        .AllAsNoTracking()
                        .Where(x => x.IsAvailable)
                        .OrderBy(x => x.Name))
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<IndexServiceViewModel>> GetAvailableServicesAsync()
            => await ServiceMapper.ProjectToIndexViewModels(
                    this.servicesRepository
                        .AllAsNoTracking()
                        .Where(x => x.IsAvailable)
                        .OrderBy(x => x.Name))
                .ToListAsync();

        // Inline projection (not Mapperly): this targets the SalonServiceInputModel form input model,
        // which inherits an IFormFile (Image) from BaseInputModel. Projecting an entity into an input
        // model via Mapperly ProjectTo is an anti-pattern, so this read is built inline by design.

        /// <inheritdoc/>
        public async Task<SalonServiceInputModel?> GetForEditAsync(int id)
            => await this.servicesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new SalonServiceInputModel
                {
                    Description = x.Description,
                    DurationMinutes = x.DurationMinutes,
                    Id = x.Id,
                    ImageUrl = x.ImageUrl,
                    Name = x.Name,
                    Price = x.Price,
                })
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task UpdateAsync(
            int id,
            string name,
            string description,
            decimal price,
            int durationMinutes)
        {
            var service = await this.servicesRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service with id '{id}' was not found.");
            }

            service.Description = description;
            service.DurationMinutes = durationMinutes;
            service.Name = name;
            service.Price = price;

            await this.servicesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateImageAsync(int id, string imageUrl)
        {
            var service = await this.servicesRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service with id '{id}' was not found.");
            }

            service.ImageUrl = imageUrl;

            await this.servicesRepository.SaveChangesAsync();
        }
    }
}
