namespace BeautyBooking.Web.ViewModels.Services
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;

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

        /// <summary>Gets or sets the id of the category this service belongs to.</summary>
        [Required]
        public int CategoryId { get; set; }

        /// <summary>Gets or sets the service description.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.DescriptionMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Description,
            MinimumLength = GlobalConstants.DataValidations.DescriptionMinLength)]
        public string Description { get; set; }
    }
}
