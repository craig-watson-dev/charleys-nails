// Web/CharleysNails.Web/Helpers/UploadedImagePath.cs

namespace CharleysNails.Web.Helpers
{
    using System;
    using System.IO;

    /// <summary>
    /// Maps a stored uploaded-image URL back to its file on disk, refusing anything that
    /// would resolve outside the uploads folder. Image URLs can arrive from posted form
    /// fields, so they must never be trusted to build a delete path directly.
    /// </summary>
    public static class UploadedImagePath
    {
        /// <summary>
        /// The URL prefix stored for uploaded images.
        /// </summary>
        public const string UrlPrefix = "/Images/Uploads/";

        /// <summary>
        /// Gets the physical folder new uploads are written to. Its path segments must match
        /// <see cref="UrlPrefix"/> exactly, including case: static files are served by path,
        /// and on a case-sensitive file system a mismatch makes every uploaded image a 404.
        /// </summary>
        /// <param name="webRootPath">The web root (wwwroot) physical path.</param>
        /// <returns>The uploads folder path.</returns>
        public static string GetUploadsFolder(string webRootPath)
            => Path.Combine(webRootPath, "Images", "Uploads");

        /// <summary>
        /// Resolves an uploaded-image URL to a physical file path inside the uploads folder
        /// (<c>{webRoot}/Images/Uploads</c>, the folder new uploads are written to).
        /// </summary>
        /// <param name="webRootPath">The application's web root path.</param>
        /// <param name="imageUrl">The stored image URL, e.g. <c>/Images/Uploads/abc.png</c>.</param>
        /// <param name="physicalPath">The resolved file path when the URL is safe; otherwise null.</param>
        /// <returns>
        /// True only when the URL names a single file directly inside the uploads folder.
        /// </returns>
        public static bool TryResolve(string webRootPath, string? imageUrl, out string? physicalPath)
        {
            physicalPath = null;

            if (string.IsNullOrEmpty(webRootPath)
                || string.IsNullOrEmpty(imageUrl)
                || !imageUrl.StartsWith(UrlPrefix, StringComparison.Ordinal))
            {
                return false;
            }

            var fileName = imageUrl.Substring(UrlPrefix.Length);

            // Only a bare file name is allowed: no separators, no "." / "..", no rooted paths.
            if (fileName.Length == 0
                || fileName == "."
                || fileName == ".."
                || fileName.IndexOfAny(new[] { '/', '\\', ':' }) >= 0
                || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return false;
            }

            var uploadsRoot = Path.GetFullPath(GetUploadsFolder(webRootPath));
            var candidate = Path.GetFullPath(Path.Combine(uploadsRoot, fileName));

            // Belt and braces: the resolved file's folder must be exactly the uploads folder.
            if (!string.Equals(
                    Path.GetDirectoryName(candidate),
                    uploadsRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                    StringComparison.Ordinal))
            {
                return false;
            }

            physicalPath = candidate;
            return true;
        }
    }
}
