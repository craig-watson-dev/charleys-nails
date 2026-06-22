// Web/CharleysNails.Web.ViewModels/Salons/SalonInputModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common;

    /// <summary>
    /// Input model used when creating a new salon.
    /// </summary>
    public class SalonInputModel : BaseInputModel
    {
        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.AddressMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Address,
            MinimumLength = GlobalConstants.DataValidations.AddressMinLength)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon city.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.CityMaxLength)]
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon contact email address.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.EmailMaxLength)]
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon name.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Name,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon phone number.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.PhoneMaxLength)]
        public string Phone { get; set; } = string.Empty;
    }
}
