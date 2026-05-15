namespace BeautyBooking.Web.ViewModels.SalonServices
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// Lightweight view model for checking whether a service is available at a given salon.
    /// </summary>
    public class SalonServiceSimpleViewModel : IMapFrom<SalonService>
    {
        /// <summary>Gets or sets the id of the salon.</summary>
        public string SalonId { get; set; }

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets whether this service is currently available at the salon.</summary>
        public bool Available { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        public decimal Price { get; set; }
    }
}
