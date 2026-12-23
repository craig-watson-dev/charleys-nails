namespace CharleysNails.Web.Helpers
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Validates uploaded image files by checking the file extension against a known-safe
    /// allowlist and verifying the file content matches a recognised image magic-byte signature.
    /// Both checks must pass — a spoofed ContentType or mismatched extension will fail.
    /// </summary>
    internal static class ImageFileValidator
    {
        internal const string ErrorMessage = "Only JPG, PNG, GIF and WebP images up to 1 MB are allowed.";

        private const int MaxFileLengthInBytes = 1 * 1024 * 1024;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        internal static bool IsValidImage([NotNullWhen(true)] IFormFile? file)
        {
            // The input models check the size too, but the edit pages drop that result along
            // with the "image required" error, so it is enforced here for every upload.
            if (file == null || file.Length == 0 || file.Length > MaxFileLengthInBytes)
            {
                return false;
            }

            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || Array.IndexOf(AllowedExtensions, extension) < 0)
            {
                return false;
            }

            using var stream = file.OpenReadStream();
            var header = new byte[12];
            var bytesRead = stream.Read(header, 0, header.Length);

            if (bytesRead < 3)
            {
                return false;
            }

            // JPEG: FF D8 FF
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            {
                return true;
            }

            // PNG: 89 50 4E 47
            if (bytesRead >= 4 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47)
            {
                return true;
            }

            // GIF: 47 49 46 (GIF87a / GIF89a)
            if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46)
            {
                return true;
            }

            // WebP: RIFF (52 49 46 46) at bytes 0–3, WEBP (57 45 42 50) at bytes 8–11
            if (bytesRead == 12 &&
                header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
            {
                return true;
            }

            return false;
        }
    }
}
