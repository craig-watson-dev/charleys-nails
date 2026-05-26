namespace BeautyBooking.Services.Data.Cities
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Cities;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for cities.
    /// </summary>
    public class CitiesService : ICitiesService
    {
        private readonly IDeletableEntityRepository<City> citiesRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="CitiesService"/>.
        /// </summary>
        /// <param name="citiesRepository">The repository used to access city data.</param>
        public CitiesService(IDeletableEntityRepository<City> citiesRepository)
        {
            this.citiesRepository = citiesRepository;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CityViewModel>> GetAllAsync() =>
            await CityMapper.ProjectToViewModels(
                this.citiesRepository.All().OrderBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<CitySelectListViewModel>> GetAllForSelectAsync() =>
            await CityMapper.ProjectToSelectViewModels(
                this.citiesRepository.All().OrderBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task AddAsync(string name)
        {
            await this.citiesRepository.AddAsync(new City
            {
                Name = name,
            });
            await this.citiesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(int id) =>
            await this.citiesRepository.AllAsNoTracking().AnyAsync(x => x.Id == id);

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var city =
                await this.citiesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            this.citiesRepository.Delete(city);
            await this.citiesRepository.SaveChangesAsync();
        }
    }
}