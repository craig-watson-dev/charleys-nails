// Services/CharleysNails.Services.Data/Services/IServicesService.cs
namespace CharleysNails.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Web.ViewModels.Home;
    using CharleysNails.Web.ViewModels.SalonServices;

    /// <summary>
    /// Defines service data operations used by the application.
    /// </summary>
    public interface IServicesService
    {
        /// <summary>
        /// Creates a new nail service. The service is available for booking as soon as it is created.
        /// </summary>
        Task<int> AddAsync(
            string name,
            string description,
            decimal price,
            int durationMinutes,
            string imageUrl);

        /// <summary>
        /// Toggles the availability of the service with the specified id.
        /// </summary>
        Task ChangeAvailabilityAsync(int id);

        /// <summary>
        /// Soft-deletes the service with the specified id.
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Gets all active service ids.
        /// </summary>
        Task<IEnumerable<int>> GetAllIdsAsync();

        /// <summary>
        /// Gets all services, including unavailable ones, for staff management.
        /// </summary>
        Task<IEnumerable<StaffServiceViewModel>> GetAllForStaffAsync();

        /// <summary>
        /// Gets only the available services for the public services listing.
        /// </summary>
        Task<IEnumerable<StaffServiceViewModel>> GetAllAvailableAsync();

        /// <summary>
        /// Gets services displayed on the home page.
        /// </summary>
        Task<IEnumerable<IndexServiceViewModel>> GetAvailableServicesAsync();

        /// <summary>
        /// Gets a service edit model by id.
        /// </summary>
        Task<SalonServiceInputModel?> GetForEditAsync(int id);

        /// <summary>
        /// Updates an existing nail service.
        /// </summary>
        Task UpdateAsync(
            int id,
            string name,
            string description,
            decimal price,
            int durationMinutes);

        /// <summary>
        /// Updates the image URL for an existing service.
        /// </summary>
        Task UpdateImageAsync(int id, string imageUrl);
    }
}
