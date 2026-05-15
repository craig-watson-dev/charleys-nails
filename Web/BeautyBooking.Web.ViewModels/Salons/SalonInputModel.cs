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

        /// <summary>Gets or sets the id of the category this salon specialises in.</summary>
        [Required]
        public int CategoryId { get; set; }

        /// <summary>Gets or sets the id of the city where the salon is located.</summary>
        [Required]
        public int CityId { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.AddressMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Address,
            MinimumLength = GlobalConstants.DataValidations.AddressMinLength)]
        public string Address { get; set; }

        /// <summary>Gets or sets the uploaded salon image file (JPG or PNG, max 1 MB).</summary>
        [DataType(DataType.Upload)]
        [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
        public IFormFile Image { get; set; }
    }
}
