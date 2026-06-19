// Web/CharleysNails.Web.ViewModels/Common/CustomValidationAttributes/ValidateImageFileAttribute.cs
namespace CharleysNails.Web.ViewModels.Common.CustomValidationAttributes
{
    using System.ComponentModel.DataAnnotations;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Validates an uploaded image file when provided.
    /// Accepted file types are JPG, JPEG, and PNG,
    /// and the maximum file size is 1 MB.
    /// </summary>
    public class ValidateImageFileAttribute : ValidationAttribute
    {
        private const int MaxFileLengthInBytes = 1 * 1024 * 1024;

        /// <inheritdoc/>
        public override bool IsValid(object? value)
        {
            var file = value as IFormFile;

            // File uploads are optional unless combined with RequiredAttribute.
            if (file == null)
            {
                return true;
            }

            if (file.Length > MaxFileLengthInBytes)
            {
                return false;
            }

            var contentType = file.ContentType.ToLowerInvariant();

            return contentType == "image/jpg"
                   || contentType == "image/jpeg"
                   || contentType == "image/png";
        }
    }
}
