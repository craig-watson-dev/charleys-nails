// BeautyBooking.Web.ViewModels/Common/BaseInputModel.cs
using System.ComponentModel.DataAnnotations;
using BeautyBooking.Common;
using BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes;
using Microsoft.AspNetCore.Http;

namespace BeautyBooking.Web.ViewModels.Common;

public abstract class BaseInputModel
{
    [RequiredFile(ErrorMessage = "Please select an image.")]
    [DataType(DataType.Upload)]
    [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
    public IFormFile? Image { get; set; }
}
