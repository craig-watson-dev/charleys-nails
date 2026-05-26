namespace BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes
{
    using System.ComponentModel.DataAnnotations;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Validates an uploaded file WHEN PROVIDED: accepted types are JPG, PNG, GIF, or WebP,
    /// and the file must be no larger than 1 MB. A null value is treated as valid — use a
    /// separate <see cref="RequiredAttribute"/> when the image is mandatory.
    /// </summary>
    public class ValidateImageFileAttribute : ValidationAttribute
    {
        private const int MaxFileLengthInBytes = 1048576; // = (1 * 1024 * 1024) = 1 MB;

        /// <inheritdoc/>
        public override bool IsValid(object value)
        {
            IFormFile file = value as IFormFile;

            if (file == null)
            {
                return true;
            }

            if (file.Length > MaxFileLengthInBytes)
            {
                return false;
            }

            var contentType = file.ContentType.ToLower();

            if (contentType != "image/jpg"
                && contentType != "image/jpeg"
                && contentType != "image/png"
                && contentType != "image/gif"
                && contentType != "image/webp")
            {
                return false;
            }

            return true;
        }
    }
}
