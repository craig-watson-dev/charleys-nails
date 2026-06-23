// Services/CharleysNails.Services.Data/Services/ServicesService.cs
namespace CharleysNails.Services.Data.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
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
            int durationMinutes,
            string imageUrl)
        {
            var service = new Service
            {
                Description = description,
                DurationMinutes = durationMinutes,
                ImageUrl = imageUrl,
                Name = name,
            };

            await this.servicesRepository.AddAsync(service);
            await this.servicesRepository.SaveChangesAsync();

            return service.Id;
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
        public async Task<IEnumerable<IndexServiceViewModel>>
            GetAvailableServicesAsync()
            => await this.servicesRepository
                .AllAsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new IndexServiceViewModel
                {
                    Description = x.Description,
                    ImageUrl = x.ImageUrl,
                    Name = x.Name,
                    ServiceId = x.Id,
                })
                .ToListAsync();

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
