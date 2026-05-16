namespace BeautyBooking.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using BeautyBooking.Web.ViewModels.Services;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting nail services.
    /// </summary>
    public interface IServicesService
    {
        /// <summary>
        /// Returns all services as <see cref="ServiceViewModel"/> ordered by category then id.
        /// </summary>
        /// <returns>A collection of projected services.</returns>
        Task<IEnumerable<ServiceViewModel>> GetAllAsync();

        /// <summary>
        /// Returns the ids of all services belonging to the given category.
        /// </summary>
        /// <param name="categoryId">The category id to filter by.</param>
        /// <returns>A collection of service ids in that category.</returns>
        Task<IEnumerable<int>> GetAllIdsByCategoryAsync(int categoryId);

        /// <summary>
        /// Creates and persists a new service, returning its generated id.
        /// </summary>
        /// <param name="name">The service name.</param>
        /// <param name="categoryId">The id of the category this service belongs to.</param>
        /// <param name="description">A description of the service.</param>
        /// <returns>The id of the newly created service.</returns>
        Task<int> AddAsync(string name, int categoryId, string description);

        /// <summary>
        /// Soft-deletes the service with the given id.
        /// </summary>
        /// <param name="id">The service id.</param>
        Task DeleteAsync(int id);
    }
}