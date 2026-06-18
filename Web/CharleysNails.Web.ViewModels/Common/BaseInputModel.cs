// CharleysNails.Web.ViewModels/Common/BaseInputModel.cs
namespace CharleysNails.Web.ViewModels.Common;

using System.ComponentModel.DataAnnotations;

using CharleysNails.Data.Common;
using CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;
using Microsoft.AspNetCore.Http;

public abstract class BaseInputModel
{
    [RequiredFile(ErrorMessage = "Please select an image.")]
    [DataType(DataType.Upload)]
    [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
    public IFormFile? Image { get; set; }
}
