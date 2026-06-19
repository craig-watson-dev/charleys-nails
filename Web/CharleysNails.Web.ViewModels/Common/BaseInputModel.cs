// CharleysNails.Web.ViewModels/Common/BaseInputModel.cs

using System.ComponentModel.DataAnnotations;

using CharleysNails.Data.Common;
using CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;
using Microsoft.AspNetCore.Http;

namespace CharleysNails.Web.ViewModels.Common;
public abstract class BaseInputModel
{
    [RequiredFile(ErrorMessage = "Please select an image.")]
    [DataType(DataType.Upload)]
    [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
    public IFormFile? Image { get; set; }
}
