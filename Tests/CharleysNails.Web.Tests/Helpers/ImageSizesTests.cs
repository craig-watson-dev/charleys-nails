// Tests/CharleysNails.Web.Tests/Helpers/ImageSizesTests.cs
namespace CharleysNails.Web.Tests.Helpers
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Http;
    using SkiaSharp;
    using Xunit;

    /// <summary>
    /// Tests for <see cref="ImageSizes"/> and the uploads that use it.
    /// </summary>
    public sealed class ImageSizesTests : IDisposable
    {
        private readonly string webRoot = Directory.CreateTempSubdirectory("imageSizes").FullName;

        public void Dispose() => Directory.Delete(this.webRoot, recursive: true);

        [Fact]
        public void CreateWritesACopyAtEachWidthAndKeepsTheShape()
        {
            this.WriteImage("wide.png", 2000, 1000);

            Assert.True(ImageSizes.Create(Path.Combine(this.webRoot, "wide.png")));

            var copies = ImageSizes.Find(this.webRoot, "/wide.png");
            Assert.Equal(new[] { 320, 640, 960, 1280 }, copies.Select(x => x.Width));
            foreach (var (width, url) in copies)
            {
                using var copy = SKBitmap.Decode(Path.Join(this.webRoot, url));
                Assert.Equal((width, width / 2), (copy.Width, copy.Height));
            }
        }

        [Fact]
        public void CreateDoesNotEnlargeASmallImage()
        {
            this.WriteImage("small.png", 500, 250);

            ImageSizes.Create(Path.Combine(this.webRoot, "small.png"));

            Assert.Equal(new[] { 320, 640 }, ImageSizes.Find(this.webRoot, "/small.png").Select(x => x.Width));
            using var largest = SKBitmap.Decode(Path.Combine(this.webRoot, "small-640.webp"));
            Assert.Equal(500, largest.Width);
        }

        // The picture is red on the left and blue on the right as stored. Each EXIF orientation says
        // which way it should be shown, so it says where red ends up.
        [Theory]
        [InlineData(1, "left")]
        [InlineData(2, "right")]
        [InlineData(3, "right")]
        [InlineData(4, "left")]
        [InlineData(5, "top")]
        [InlineData(6, "top")]
        [InlineData(7, "bottom")]
        [InlineData(8, "bottom")]
        public void CreateTurnsAPhonePhotoUpright(byte orientation, string redSide)
        {
            using var bitmap = new SKBitmap(400, 200);
            using (var canvas = new SKCanvas(bitmap))
            using (var red = new SKPaint { Color = SKColors.Red })
            {
                canvas.Clear(SKColors.Blue);
                canvas.DrawRect(0, 0, 200, 200, red);
            }

            var jpeg = bitmap.Encode(SKEncodedImageFormat.Jpeg, 95).ToArray();
            var exif = new byte[]
            {
                0xFF, 0xE1, 0, 34, (byte)'E', (byte)'x', (byte)'i', (byte)'f', 0, 0,
                (byte)'M', (byte)'M', 0, 42, 0, 0, 0, 8, 0, 1, 0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, orientation, 0, 0, 0, 0, 0, 0,
            };
            var path = Path.Combine(this.webRoot, "phone.jpg");
            File.WriteAllBytes(path, jpeg.Take(2).Concat(exif).Concat(jpeg.Skip(2)).ToArray());

            ImageSizes.Create(path);

            using var copy = SKBitmap.Decode(Path.Combine(this.webRoot, "phone-320.webp"));
            var isSideways = redSide is "top" or "bottom";
            Assert.Equal(isSideways, copy.Height > copy.Width);
            var (x, y) = redSide switch
            {
                "left" => (10, copy.Height / 2),
                "right" => (copy.Width - 10, copy.Height / 2),
                "top" => (copy.Width / 2, 10),
                _ => (copy.Width / 2, copy.Height - 10),
            };
            Assert.True(copy.GetPixel(x, y).Red > 200, $"Red is not at the {redSide}.");
            Assert.True(copy.GetPixel(copy.Width - 1 - x, copy.Height - 1 - y).Blue > 200);
        }

        [Fact]
        public void AFileThatIsNotAnImageGetsNoCopies()
        {
            var path = Path.Combine(this.webRoot, "broken.png");
            File.WriteAllBytes(path, new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3 });

            Assert.False(ImageSizes.Create(path));

            Assert.Empty(ImageSizes.Find(this.webRoot, "/broken.png"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("https://example.com/photo.png")]
        public void FindIgnoresImagesThatAreNotOnTheSite(string? imageUrl)
        {
            Assert.Empty(ImageSizes.Find(this.webRoot, imageUrl));
        }

        [Fact]
        public async Task ABlogUploadGetsCopiesAndDeletingItRemovesThem()
        {
            this.WriteImage("upload.png", 700, 350);
            using var content = File.OpenRead(Path.Combine(this.webRoot, "upload.png"));
            var file = new FormFile(content, 0, content.Length, "Image", "upload.png");

            var url = await UploadedImageStore.SaveAsync(this.webRoot, file, createSizes: true);
            Assert.Equal(3, ImageSizes.Find(this.webRoot, url).Count);

            UploadedImageStore.TryDelete(this.webRoot, url);
            Assert.Empty(Directory.GetFiles(UploadedImagePath.GetUploadsFolder(this.webRoot)));
        }

        private void WriteImage(string name, int width, int height)
        {
            using var bitmap = new SKBitmap(width, height);
            bitmap.Erase(SKColors.Purple);
            using var file = File.Create(Path.Combine(this.webRoot, name));
            bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
        }
    }
}
