// Web/CharleysNails.Web.ViewModels/Salons/SalonServiceViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// View model representing a service offered by a salon.
    /// </summary>
    public class SalonServiceViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the service
        /// is currently available at the salon.
        /// </summary>
        public bool Available { get; set; }

        /// <summary>
        /// Gets or sets the duration of the service in minutes.
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the service image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service price at the salon.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int SalonId { get; set; }

        /// <summary>
        /// Gets or sets the service description.
        /// </summary>
        public string ServiceDescription { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the service name.
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;
    }
}
