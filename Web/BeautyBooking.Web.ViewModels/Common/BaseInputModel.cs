// BeautyBooking.Web.ViewModels/Common/BaseInputModel.cs
namespace BeautyBooking.Web.ViewModels.Common;

using System.ComponentModel.DataAnnotations;

using BeautyBooking.Data.Common;
using BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes;
using Microsoft.AspNetCore.Http;

public abstract class BaseInputModel
{
    [RequiredFile(ErrorMessage = "Please select an image.")]
    [DataType(DataType.Upload)]
    [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
    public IFormFile? Image { get; set; }
}
