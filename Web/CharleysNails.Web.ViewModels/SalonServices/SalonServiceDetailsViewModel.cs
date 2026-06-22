// Web/CharleysNails.Web.ViewModels/SalonServices/SalonServiceDetailsViewModel.cs
namespace CharleysNails.Web.ViewModels.SalonServices
{
    /// <summary>
    /// View model representing detailed service information displayed
    /// for a salon service booking page.
    /// </summary>
    public class SalonServiceDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        public string SalonAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon city name.
        /// </summary>
        public string SalonCityName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int SalonId { get; set; }

        /// <summary>
        /// Gets or sets the salon display name.
        /// </summary>
        public string SalonName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service price.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the service display name.
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;
    }
}
