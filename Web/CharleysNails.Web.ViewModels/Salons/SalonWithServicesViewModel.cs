namespace CharleysNails.Web.ViewModels.Salons
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the salon detail page, including the salon's available services.
    /// </summary>
    public class SalonWithServicesViewModel
    {
        /// <summary>Gets or sets the unique salon id.</summary>
        public string? Id { get; set; }

        /// <summary>Gets or sets the display name of the salon.</summary>
        public string? Name { get; set; }

        /// <summary>Gets or sets the URL of the salon's representative image.</summary>
        public string? ImageUrl { get; set; }

        /// <summary>Gets or sets the name of the city where the salon is located.</summary>
        public string? CityName { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        public string? Address { get; set; }

        /// <summary>Gets or sets the phone number for the salon.</summary>
        public string? Phone { get; set; }

        /// <summary>Gets or sets the contact email for the salon.</summary>
        public string? ContactEmail { get; set; }

        /// <summary>Gets or sets the average star rating for the salon.</summary>
        public double Rating { get; set; } = 0;

        /// <summary>Gets or sets the total number of users who have rated the salon.</summary>
        public int RatersCount { get; set; } = 0;

        /// <summary>Gets or sets the services offered by this salon.</summary>
        public virtual ICollection<SalonServiceViewModel>? Services { get; set; }
    }
}
