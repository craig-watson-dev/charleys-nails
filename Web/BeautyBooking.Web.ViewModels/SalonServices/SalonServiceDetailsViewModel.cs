namespace BeautyBooking.Web.ViewModels.SalonServices
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model for displaying full details of a specific service at a specific salon.
    /// </summary>
    public class SalonServiceDetailsViewModel : IMapFrom<SalonService>
    {
        /// <summary>Gets or sets the id of the salon.</summary>
        public string SalonId { get; set; }

        /// <summary>Gets or sets the name of the salon.</summary>
        public string SalonName { get; set; }

        /// <summary>Gets or sets the city where the salon is located.</summary>
        public string SalonCityName { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        public string SalonAddress { get; set; }

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the name of the service.</summary>
        public string ServiceName { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        public decimal Price { get; set; }
    }
}
