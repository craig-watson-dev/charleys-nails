namespace BeautyBooking.Services.Data.Services
{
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
                    .OrderBy(x => x.CategoryId)
                    .ThenBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<int>> GetAllIdsByCategoryAsync(int categoryId)
        {
            ICollection<int> servicesIds =
                await this.servicesRepository
                .All()
                .Where(x => x.CategoryId == categoryId)
                .OrderBy(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync();
            return servicesIds;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<int>> GetAllIdsAsync() =>
            await this.servicesRepository.All()
                .OrderBy(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<int> AddAsync(string name, string description)
        {
            var service = new Service
            {
                Name = name,
                Description = description,
            };
            await this.servicesRepository.AddAsync(service);
            await this.servicesRepository.SaveChangesAsync();
            return service.Id;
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