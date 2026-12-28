// Web/CharleysNails.Web/Helpers/ImageSizes.cs

namespace CharleysNails.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using SkiaSharp;

    /// <summary>
    /// Makes and finds the smaller WebP copies of an image, so a page can offer the browser one
    /// close to the size it is shown at. The copies are next to the original:
    /// <c>Photo.png</c> has <c>Photo-320.webp</c>, <c>Photo-640.webp</c> and so on.
    /// </summary>
    public static class ImageSizes
    {
        private const int Quality = 75;

        // Decoding takes 4 bytes a pixel, and a small file can hold a very large picture.
        private const long MaxPixels = 50_000_000;

        private static readonly int[] Widths = { 320, 640, 960, 1280 };

        /// <summary>
        /// Writes the smaller copies of an image. An image narrower than a size is copied at its own
        /// width and gets no larger copies.
        /// </summary>
        /// <param name="imagePath">The original image file.</param>
        /// <returns>
        /// False, with no copies written, for an animation or a file that cannot be read as an image.
        /// Pages then use the original.
        /// </returns>
        public static bool Create(string imagePath)
        {
            using var original = Read(imagePath);
            if (original == null)
            {
                return false;
            }

            foreach (var width in Widths)
            {
                var newWidth = Math.Min(width, original.Width);
                var newHeight = Math.Max(1, (int)Math.Round(original.Height * (double)newWidth / original.Width));

                using var resized = original.Resize(
                    new SKImageInfo(newWidth, newHeight),
                    new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
                using var data = resized.Encode(SKEncodedImageFormat.Webp, Quality);
                using var file = File.Create(GetName(imagePath, width));
                data.SaveTo(file);

                if (newWidth < width)
                {
                    break;
                }
            }

            return true;
        }

        /// <summary>
        /// Finds the smaller copies of an image, smallest first.
        /// </summary>
        /// <param name="webRootPath">The web root (wwwroot) physical path.</param>
        /// <param name="imageUrl">The original image's URL, such as <c>/Images/Blog/Photo.png</c>.</param>
        /// <returns>The width and URL of each copy; empty if there are none.</returns>
        public static IReadOnlyList<(int Width, string Url)> Find(string webRootPath, string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith('/'))
            {
                return Array.Empty<(int Width, string Url)>();
            }

            return Widths
                .Select(width => (Width: width, Url: GetName(imageUrl, width)))
                .Where(copy => File.Exists(Path.Join(webRootPath, copy.Url)))
                .ToList();
        }

        /// <summary>
        /// Deletes the smaller copies of an image.
        /// </summary>
        /// <param name="imagePath">The original image file.</param>
        public static void Delete(string imagePath)
        {
            foreach (var width in Widths)
            {
                File.Delete(GetName(imagePath, width));
            }
        }

        private static string GetName(string original, int width)
            => original[..^Path.GetExtension(original).Length] + "-" + width + ".webp";

        private static SKBitmap? Read(string imagePath)
        {
            using var codec = SKCodec.Create(imagePath);
            if (codec == null || codec.FrameCount > 1 || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
            {
                return null;
            }

            var bitmap = SKBitmap.Decode(codec);
            return bitmap == null ? null : Upright(bitmap, codec.EncodedOrigin);
        }

        // A phone stores a photo as the sensor saw it, with a note of how to turn it. The copies do
        // not carry that note, so the picture itself is turned.
        private static SKBitmap Upright(SKBitmap bitmap, SKEncodedOrigin origin)
        {
            float w = bitmap.Width;
            float h = bitmap.Height;
            SKMatrix? turn = origin switch
            {
                SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
                SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
                SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
                SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
                SKEncodedOrigin.RightTop => new SKMatrix(0, -1, h, 1, 0, 0, 0, 0, 1),
                SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, h, -1, 0, w, 0, 0, 1),
                SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, w, 0, 0, 1),
                _ => null,
            };

            if (turn == null)
            {
                return bitmap;
            }

            using (bitmap)
            {
                var isSideways = origin >= SKEncodedOrigin.LeftTop;
                var upright = new SKBitmap(isSideways ? bitmap.Height : bitmap.Width, isSideways ? bitmap.Width : bitmap.Height);
                using var canvas = new SKCanvas(upright);
                canvas.SetMatrix(turn.Value);
                canvas.DrawBitmap(bitmap, 0, 0, SKSamplingOptions.Default);
                return upright;
            }
        }
    }
}
