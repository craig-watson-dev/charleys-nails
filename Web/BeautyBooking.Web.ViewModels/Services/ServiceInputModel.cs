// BeautyBooking.Web.ViewModels/Services/ServiceInputModel.cs
namespace BeautyBooking.Web.ViewModels.Services;

using System.ComponentModel.DataAnnotations;
using BeautyBooking.Common;
using BeautyBooking.Web.ViewModels.Common;

public class ServiceInputModel : BaseInputModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(GlobalConstants.DataValidations.NameMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Name,
        MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
    public string Name { get; set; }

    [Required]
    [StringLength(GlobalConstants.DataValidations.DescriptionMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Description,
        MinimumLength = GlobalConstants.DataValidations.DescriptionMinLength)]
    public string Description { get; set; }

    [Required]
    [Range(1, 480)]
    public int? DurationMinutes { get; set; }

    [Required]
    [Range(0, 10000)]
    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }
}
