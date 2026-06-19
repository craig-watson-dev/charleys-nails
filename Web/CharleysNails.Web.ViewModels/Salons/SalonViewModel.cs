namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// View model representing a salon for listing and detail displays.
    /// </summary>
    public class SalonViewModel
    {
        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the salon name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon city name.
        /// </summary>
        public string CityName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        public string Address { get; set; } = string.Empty;
    }
}
