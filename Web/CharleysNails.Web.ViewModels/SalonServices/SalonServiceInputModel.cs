// Web/CharleysNails.Web.ViewModels/SalonServices/SalonServiceInputModel.cs
namespace CharleysNails.Web.ViewModels.SalonServices
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common;

    /// <summary>
    /// Input model used when creating or editing a salon service.
    /// </summary>
    public class SalonServiceInputModel : BaseInputModel
    {
        /// <summary>
        /// Gets or sets the service description.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.DescriptionMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Description,
            MinimumLength = GlobalConstants.DataValidations.DescriptionMinLength)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service duration in minutes.
        /// </summary>
        [Required]
        [Range(1, 480)]
        public int? DurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the current service image URL.
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Gets or sets the service name.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Name,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service price.
        /// </summary>
        [Required]
        [Range(0, 10000)]
        public decimal? Price { get; set; }
    }
}
