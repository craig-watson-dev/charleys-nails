namespace BeautyBooking.Services.Data.Cities
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using BeautyBooking.Web.ViewModels.Cities;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting cities.
    /// </summary>
    public interface ICitiesService
    {
        /// <summary>
        /// Returns all cities as <see cref="CityViewModel"/> ordered by id.
        /// </summary>
        /// <returns>A collection of projected cities.</returns>
        Task<IEnumerable<CityViewModel>> GetAllAsync();

        /// <summary>
        /// Returns all cities as <see cref="CitySelectListViewModel"/> for HTML select lists.
        /// </summary>
        /// <returns>A collection of select list city projections.</returns>
        Task<IEnumerable<CitySelectListViewModel>> GetAllForSelectAsync();

        /// <summary>
        /// Creates and persists a new city.
        /// </summary>
        /// <param name="name">The city name.</param>
        Task AddAsync(string name);

        /// <summary>
        /// Returns true if a city with the given id exists.
        /// </summary>
        /// <param name="id">The city id.</param>
        Task<bool> ExistsAsync(int id);

        /// <summary>
        /// Soft-deletes the city with the given id.
        /// </summary>
        /// <param name="id">The city id.</param>
        Task DeleteAsync(int id);
    }
}