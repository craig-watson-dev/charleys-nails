namespace BeautyBooking.Web.ViewModels.Services
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Form input model for creating a new nail service.
    /// </summary>
    public class ServiceInputModel
    {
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

        /// <summary>Gets or sets the service image file (JPG or PNG, max 1 MB).</summary>
        [Required(ErrorMessage = "Please select a service image.")]
        public IFormFile Image { get; set; }
    }
}
