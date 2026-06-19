// CharleysNails.Web.ViewModels/SalonServices/SalonServiceInputModel.cs

using System.ComponentModel.DataAnnotations;

using CharleysNails.Data.Common;
using CharleysNails.Web.ViewModels.Common;

namespace CharleysNails.Web.ViewModels.SalonServices;
public class SalonServiceInputModel : BaseInputModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(
        GlobalConstants.DataValidations.NameMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Name,
        MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(
        GlobalConstants.DataValidations.DescriptionMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Description,
        MinimumLength = GlobalConstants.DataValidations.DescriptionMinLength)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, 480)]
    public int? DurationMinutes { get; set; }

    [Required]
    [Range(0, 10000)]
    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }
}
