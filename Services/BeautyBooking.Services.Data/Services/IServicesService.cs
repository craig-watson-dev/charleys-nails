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
        /// Returns the ids of all active services.
        /// </summary>
        /// <returns>A collection of all service ids.</returns>
        Task<IEnumerable<int>> GetAllIdsAsync();

        /// <summary>
        /// Creates and persists a new service, returning its generated id.
        /// </summary>
        /// <param name="name">The service name.</param>
        /// <param name="description">A description of the service.</param>
        /// <returns>The id of the newly created service.</returns>
        Task<int> AddAsync(string name, string description, int durationMinutes, string imageUrl);

        /// <summary>
        /// Updates the editable fields of the service with the given id.
        /// </summary>
        /// <param name="id">The service id.</param>
        /// <param name="name">The new service name.</param>
        /// <param name="description">The new service description.</param>
        /// <param name="durationMinutes">The new service duration in minutes.</param>
        Task UpdateAsync(int id, string name, string description, int durationMinutes);

        /// <summary>
        /// Returns the service projected for editing, including the per-salon price.
        /// </summary>
        /// <param name="salonId">The salon id used to look up the price.</param>
        /// <param name="serviceId">The service id.</param>
        Task<BeautyBooking.Web.ViewModels.Services.ServiceInputModel> GetForEditAsync(string salonId, int serviceId);

        /// <summary>
        /// Updates the image URL of the service with the given id.
        /// </summary>
        /// <param name="id">The service id.</param>
        /// <param name="imageUrl">The new image URL.</param>
        Task UpdateImageAsync(int id, string imageUrl);

        /// <summary>
        /// Soft-deletes the service with the given id.
        /// </summary>
        /// <param name="id">The service id.</param>
        Task DeleteAsync(int id);
    }
}