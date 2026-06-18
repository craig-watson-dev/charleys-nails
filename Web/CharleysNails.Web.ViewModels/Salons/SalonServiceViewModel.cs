namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// View model representing a service offered by a salon, used within the salon detail page.
    /// </summary>
    public class SalonServiceViewModel
    {
        /// <summary>Gets or sets the id of the salon.</summary>
        public string? SalonId { get; set; }

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the name of the service.</summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>Gets or sets the description of the service.</summary>
        public string ServiceDescription { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether gets or sets
        ///          whether this service is currently available at the salon.
        /// </summary>
        public bool Available { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        public decimal Price { get; set; }

        /// <summary>Gets or sets the duration of the service in minutes.</summary>
        public int DurationMinutes { get; set; }

        /// <summary>Gets or sets the image URL of the service.</summary>
        public string ImageUrl { get; set; } = string.Empty;
    }
}
