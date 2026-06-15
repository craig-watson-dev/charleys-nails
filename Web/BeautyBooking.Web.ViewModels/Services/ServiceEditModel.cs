namespace BeautyBooking.Web.ViewModels.Services
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Form input model for editing an existing nail service and its price at the salon.
    /// </summary>
    public class ServiceEditModel
    {
        /// <summary>Gets or sets the service id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the service name.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Name,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the service description.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.DescriptionMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Description,
            MinimumLength = GlobalConstants.DataValidations.DescriptionMinLength)]
        public string Description { get; set; }

        /// <summary>Gets or sets the duration of the service in minutes.</summary>
        [Required]
        [Range(1, 480)]
        public int DurationMinutes { get; set; }

        /// <summary>Gets or sets the price of the service at this salon.</summary>
        [Required]
        [Range(0, 10000)]
        public decimal Price { get; set; }

        /// <summary>Gets or sets the current stored image URL (used to preserve the image when no new file is uploaded).</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets an optional replacement image file (JPG or PNG, max 1 MB).</summary>
        public IFormFile Image { get; set; }
    }
}
