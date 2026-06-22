// Web/CharleysNails.Web.ViewModels/Common/BaseInputModel.cs
namespace CharleysNails.Web.ViewModels.Common
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Base input model containing shared form fields and validation
    /// used across create and edit view models.
    /// </summary>
    public abstract class BaseInputModel
    {
        /// <summary>
        /// Gets or sets the uploaded image file.
        /// </summary>
        [RequiredFile(ErrorMessage = "Please select an image.")]
        [DataType(DataType.Upload)]
        [ValidateImageFile(ErrorMessage = GlobalConstants.ErrorMessages.Image)]
        public IFormFile? Image { get; set; }
    }
}
