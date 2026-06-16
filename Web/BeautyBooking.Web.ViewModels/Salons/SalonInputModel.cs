// BeautyBooking.Web.ViewModels/Salons/SalonInputModel.cs
using System.ComponentModel.DataAnnotations;
using BeautyBooking.Common;
using BeautyBooking.Web.ViewModels.Common;

namespace BeautyBooking.Web.ViewModels.Salons;

public class SalonInputModel : BaseInputModel
{
    [Required]
    [StringLength(GlobalConstants.DataValidations.NameMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Name,
        MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string City { get; set; }

    [Required]
    [StringLength(GlobalConstants.DataValidations.AddressMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Address,
        MinimumLength = GlobalConstants.DataValidations.AddressMinLength)]
    public string Address { get; set; }

    [MaxLength(20)]
    public string Phone { get; set; }

    [MaxLength(100)]
    public string ContactEmail { get; set; }
}
