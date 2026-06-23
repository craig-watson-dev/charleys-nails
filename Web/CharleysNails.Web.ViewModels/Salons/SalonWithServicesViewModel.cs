// Web/CharleysNails.Web.ViewModels/Salons/SalonWithServicesViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// View model representing detailed salon information.
    /// </summary>
    public class SalonWithServicesViewModel
    {
        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon city name.
        /// </summary>
        public string CityName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon contact email address.
        /// </summary>
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the salon image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon display name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon phone number.
        /// </summary>
        public string Phone { get; set; } = string.Empty;
    }
}
