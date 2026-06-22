// Web/CharleysNails.Web.ViewModels/SalonServices/SalonServiceSimpleViewModel.cs
namespace CharleysNails.Web.ViewModels.SalonServices
{
    /// <summary>
    /// Lightweight view model representing service availability at a salon.
    /// </summary>
    public class SalonServiceSimpleViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the service
        /// is currently available at the salon.
        /// </summary>
        public bool Available { get; set; }

        /// <summary>
        /// Gets or sets the service price.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public string SalonId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int ServiceId { get; set; }
    }
}
