namespace BeautyBooking.Services.Data.SalonServicesServices
{
    // BeautyBooking.Services.Data.Salons.ISalonsServicesService.cs//
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using BeautyBooking.Web.ViewModels.Home;
    using BeautyBooking.Web.ViewModels.SalonServices;

    /// <summary>
    /// Defines operations for managing the many-to-many relationship between salons and services.
    /// </summary>
    public interface ISalonServicesService
    {
        /// <summary>
        /// Returns the salon-service join record projected as a simple view model.
        /// </summary>
        /// <param name="salonId">The salon id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <returns>The projected salon-service record, or null if not found.</returns>
        Task<SalonServiceSimpleViewModel> GetByIdAsync(string salonId, int serviceId);

        /// <summary>
        /// Returns the salon-service join record projected as a details view model.
        /// </summary>
        /// <param name="salonId">The salon id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <returns>The projected salon-service details record, or null if not found.</returns>
        Task<SalonServiceDetailsViewModel> GetByIdAsDetailsAsync(string salonId, int serviceId);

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

        /// <summary>
        /// Returns all available services projected for the home page booking carousel.
        /// </summary>
        Task<IEnumerable<IndexServiceViewModel>> GetAvailableServicesAsync();

        /// <summary>
        /// Updates the price of a service at a given salon.
        /// </summary>
        /// <param name="salonId">The salon id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="price">The new price.</param>
        Task UpdatePriceAsync(string salonId, int serviceId, decimal price);
    }
}