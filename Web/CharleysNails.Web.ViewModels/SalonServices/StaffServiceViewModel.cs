// Web/CharleysNails.Web.ViewModels/SalonServices/StaffServiceViewModel.cs

namespace CharleysNails.Web.ViewModels.SalonServices
{
    /// <summary>
    /// View model representing a single service in the staff service-management grid,
    /// including unavailable services so their availability can be toggled.
    /// </summary>
    public class StaffServiceViewModel
    {
        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the service name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service price.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the service duration in minutes.
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the service image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the service is currently available for booking.
        /// </summary>
        public bool IsAvailable { get; set; }
    }
}
