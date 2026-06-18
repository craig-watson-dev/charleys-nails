namespace CharleysNails.Web.ViewModels.SalonServices
{
    /// <summary>
    /// Lightweight view model for checking whether a service is available at a given salon.
    /// </summary>
    public class SalonServiceSimpleViewModel
    {
        /// <summary>Gets or sets the id of the salon.</summary>
        public string SalonId { get; set; } = string.Empty;

        /// <summary>Gets or sets the id of the service.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets a value indicating whether gets or sets whether this service is currently available at the salon.</summary>
        public bool Available { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        public decimal Price { get; set; }
    }
}
