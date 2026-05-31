namespace BeautyBooking.Web.ViewModels.Salons
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Form input model for creating or editing a salon.
    /// </summary>
    public class SalonInputModel
    {
        /// <summary>Gets or sets the salon name.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Name,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the city where the salon is located.</summary>
        [Required]
        [MaxLength(100)]
        public string City { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.AddressMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Address,
            MinimumLength = GlobalConstants.DataValidations.AddressMinLength)]
        public string Address { get; set; }

        /// <summary>Gets or sets the uploaded salon image file (JPG or PNG, max 1 MB).</summary>
        [Required(ErrorMessage = "Image is required.")]
        [DataType(DataType.Upload)]
        [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
        public IFormFile Image { get; set; }

        /// <summary>Gets or sets the phone number for the salon.</summary>
        [MaxLength(20)]
        public string Phone { get; set; }

        /// <summary>Gets or sets the contact email for the salon.</summary>
        [MaxLength(100)]
        public string ContactEmail { get; set; }
    }
}
