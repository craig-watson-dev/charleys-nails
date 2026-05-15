namespace BeautyBooking.Web.ViewModels.Cities
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;

    /// <summary>
    /// Form input model for creating a new city.
    /// </summary>
    public class CityInputModel
    {
        /// <summary>Gets or sets the city name.</summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Name,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Name { get; set; }
    }
}
