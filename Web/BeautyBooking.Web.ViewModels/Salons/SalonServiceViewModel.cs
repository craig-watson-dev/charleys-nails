namespace BeautyBooking.Web.ViewModels.Salons
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a service offered by a salon, used within the salon detail page.
    /// </summary>
    public class SalonServiceViewModel : IMapFrom<SalonService>
    {
        /// <summary>Gets or sets the id of the salon.</summary>
        public string SalonId { get; set; }

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the name of the service.</summary>
        public string ServiceName { get; set; }

        /// <summary>Gets or sets the description of the service.</summary>
        public string ServiceDescription { get; set; }

        /// <summary>Gets or sets whether this service is currently available at the salon.</summary>
        public bool Available { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        public decimal Price { get; set; }
    }
}
