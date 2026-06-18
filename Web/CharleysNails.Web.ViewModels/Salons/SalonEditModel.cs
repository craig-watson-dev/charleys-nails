namespace CharleysNails.Web.ViewModels.Salons
{
    using System.ComponentModel.DataAnnotations;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Form input model for editing an existing salon's contact details.
    /// </summary>
    public class SalonEditModel
    {
        /// <summary>Gets or sets the salon id.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the salon name.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the city.</summary>
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        /// <summary>Gets or sets the street address.</summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>Gets or sets the phone number for the salon.</summary>
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        /// <summary>Gets or sets the contact email for the salon.</summary>
        [MaxLength(100)]
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>Gets or sets the current stored image URL (used to preserve the image when no new file is uploaded).</summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets an optional replacement image file (Admin-only; JPG or PNG, max 1 MB).</summary>
        public IFormFile Image { get; set; }
    }
}
