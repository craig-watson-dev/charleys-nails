namespace CharleysNails.Web.ViewModels.Home
{
    /// <summary>
    /// Carousel item view model for an available service on the home page.
    /// </summary>
    public class IndexServiceViewModel
    {
        /// <summary>Gets or sets the id of the salon offering this service.</summary>
        public string SalonId { get; set; } = string.Empty;

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the display name of the service.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the short description of the service.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Gets or sets the URL of the service's representative image.</summary>
        public string ImageUrl { get; set; } = string.Empty;
    }
}
