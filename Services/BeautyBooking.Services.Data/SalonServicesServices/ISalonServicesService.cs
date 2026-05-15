namespace BeautyBooking.Services.Data.SalonServicesServices
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines operations for managing the many-to-many relationship between salons and services.
    /// </summary>
    public interface ISalonServicesService
    {
        /// <summary>
        /// Returns the salon-service join record for a specific salon and service.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="salonId">The salon id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <returns>The projected salon-service record, or null if not found.</returns>
        Task<T> GetByIdAsync<T>(string salonId, int serviceId);

        /// <summary>
        /// Links a set of services to a given salon, marking each as available.
        /// </summary>
        /// <param name="salonId">The salon id to link services to.</param>
        /// <param name="servicesIds">The ids of services to link.</param>
        Task AddAsync(string salonId, IEnumerable<int> servicesIds);

        /// <summary>
        /// Links a service to a set of salons, marking each as available.
        /// </summary>
        /// <param name="salonsIds">The ids of salons to link the service to.</param>
        /// <param name="serviceId">The service id to link.</param>
        Task AddAsync(IEnumerable<string> salonsIds, int serviceId);

        /// <summary>
        /// Toggles the availability status of a service at a given salon.
        /// </summary>
        /// <param name="salonId">The salon id.</param>
        /// <param name="serviceId">The service id.</param>
        Task ChangeAvailableStatusAsync(string salonId, int serviceId);
    }
}
