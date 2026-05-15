namespace BeautyBooking.Services.Cloudinary
{
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Defines an operation for uploading images to Cloudinary.
    /// </summary>
    public interface ICloudinaryService
    {
        /// <summary>
        /// Uploads an image file to Cloudinary and returns its secure URL.
        /// </summary>
        /// <param name="pictureFile">The image file to upload.</param>
        /// <param name="fileName">The file name to use when storing the image.</param>
        /// <returns>The secure HTTPS URL of the uploaded image, or null if the upload failed.</returns>
        Task<string> UploadPictureAsync(IFormFile pictureFile, string fileName);
    }
}
