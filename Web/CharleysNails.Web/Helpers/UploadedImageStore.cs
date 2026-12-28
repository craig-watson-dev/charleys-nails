// Web/CharleysNails.Web/Helpers/UploadedImageStore.cs

namespace CharleysNails.Web.Helpers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Saves and removes user-uploaded images in the uploads folder. Shared by the staff
    /// controllers so the file naming and the safe-delete rule live in one place.
    /// </summary>
    public static class UploadedImageStore
    {
        /// <summary>
        /// Writes an uploaded image to the uploads folder under a new random file name,
        /// keeping the original extension. The caller validates the image first.
        /// </summary>
        /// <param name="webRootPath">The web root (wwwroot) physical path.</param>
        /// <param name="image">The uploaded image file.</param>
        /// <param name="createSizes">Whether to also save smaller copies; see <see cref="ImageSizes"/>.</param>
        /// <returns>The URL to store for the saved image.</returns>
        public static async Task<string> SaveAsync(string webRootPath, IFormFile image, bool createSizes = false)
        {
            var uploadsFolder = UploadedImagePath.GetUploadsFolder(webRootPath);
            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(image.FileName);
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            if (createSizes)
            {
                ImageSizes.Create(filePath);
            }

            return UploadedImagePath.UrlPrefix + fileName;
        }

        /// <summary>
        /// Deletes a previously uploaded image and its smaller copies, best effort. Only files directly inside the
        /// uploads folder are deleted, so seeded images and crafted URLs are left alone.
        /// Failures are swallowed: cleanup must never block the edit that triggered it.
        /// </summary>
        /// <param name="webRootPath">The web root (wwwroot) physical path.</param>
        /// <param name="imageUrl">The stored image URL; may come from a posted form field.</param>
        public static void TryDelete(string webRootPath, string? imageUrl)
        {
            if (!UploadedImagePath.TryResolve(webRootPath, imageUrl, out var physicalPath))
            {
                return;
            }

            try
            {
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }

                ImageSizes.Delete(physicalPath!);
            }
            catch
            {
                // Image cleanup is best-effort; do not surface to the user.
            }
        }
    }
}
