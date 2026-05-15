namespace BeautyBooking.Services.Data.Cities
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting cities.
    /// </summary>
    public interface ICitiesService
    {
        /// <summary>
        /// Returns all cities ordered by id.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <returns>A collection of projected cities.</returns>
        Task<IEnumerable<T>> GetAllAsync<T>();

        /// <summary>
        /// Creates and persists a new city.
        /// </summary>
        /// <param name="name">The city name.</param>
        Task AddAsync(string name);

        /// <summary>
        /// Soft-deletes the city with the given id.
        /// </summary>
        /// <param name="id">The city id.</param>
        Task DeleteAsync(int id);
    }
}
