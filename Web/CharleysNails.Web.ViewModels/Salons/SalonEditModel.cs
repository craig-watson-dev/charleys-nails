// Web/CharleysNails.Web.ViewModels/Salons/SalonEditModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Input model used when editing an existing salon.
    /// </summary>
    public class SalonEditModel
    {
        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.AddressMaxLength)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon city.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.CityMaxLength)]
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon contact email address.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.EmailMaxLength)]
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the uploaded replacement image file.
        /// </summary>
        [DataType(DataType.Upload)]
        [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
        public IFormFile? Image { get; set; }

        /// <summary>
        /// Gets or sets the current salon image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the salon name.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon phone number.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.PhoneMaxLength)]
        public string Phone { get; set; } = string.Empty;
    }
}
