// Tests/CharleysNails.Web.Tests/Helpers/UploadedImageStoreTests.cs

namespace CharleysNails.Web.Tests.Helpers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Http;
    using Xunit;

    public sealed class UploadedImageStoreTests : IDisposable
    {
        private readonly string webRoot =
            Path.Combine(Path.GetTempPath(), "cn-upload-store-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(this.webRoot))
            {
                Directory.Delete(this.webRoot, recursive: true);
            }
        }

        [Fact]
        public async Task SaveWritesTheFileUnderARandomNameAndReturnsItsUrl()
        {
            var content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3 };

            var url = await UploadedImageStore.SaveAsync(this.webRoot, CreateFile(content, "My Photo.PNG"));

            Assert.StartsWith(UploadedImagePath.UrlPrefix, url);
            var fileName = url.Substring(UploadedImagePath.UrlPrefix.Length);
            Assert.EndsWith(".PNG", fileName);
            Assert.DoesNotContain("My Photo", fileName);

            Assert.True(UploadedImagePath.TryResolve(this.webRoot, url, out var path));
            Assert.Equal(content, await File.ReadAllBytesAsync(path!));
        }

        [Fact]
        public async Task SaveGivesEachUploadItsOwnFile()
        {
            var first = await UploadedImageStore.SaveAsync(this.webRoot, CreateFile(new byte[] { 1 }, "a.png"));
            var second = await UploadedImageStore.SaveAsync(this.webRoot, CreateFile(new byte[] { 2 }, "a.png"));

            Assert.NotEqual(first, second);
        }

        [Fact]
        public async Task TryDeleteRemovesAnUploadedFile()
        {
            var url = await UploadedImageStore.SaveAsync(this.webRoot, CreateFile(new byte[] { 1 }, "a.png"));
            UploadedImagePath.TryResolve(this.webRoot, url, out var path);

            UploadedImageStore.TryDelete(this.webRoot, url);

            Assert.False(File.Exists(path));
        }

        [Theory]
        [InlineData("/Images/seeded.png")]
        [InlineData("/Images/Uploads/../seeded.png")]
        [InlineData("../outside.png")]
        public void TryDeleteLeavesFilesOutsideTheUploadsFolderAlone(string imageUrl)
        {
            var imagesFolder = Path.Combine(this.webRoot, "Images");
            Directory.CreateDirectory(UploadedImagePath.GetUploadsFolder(this.webRoot));
            var seeded = Path.Combine(imagesFolder, "seeded.png");
            var outside = Path.Combine(this.webRoot, "outside.png");
            File.WriteAllBytes(seeded, new byte[] { 1 });
            File.WriteAllBytes(outside, new byte[] { 1 });

            UploadedImageStore.TryDelete(this.webRoot, imageUrl);

            Assert.True(File.Exists(seeded));
            Assert.True(File.Exists(outside));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("/Images/Uploads/does-not-exist.png")]
        public void TryDeleteIgnoresMissingOrEmptyUrls(string? imageUrl)
        {
            var exception = Record.Exception(() => UploadedImageStore.TryDelete(this.webRoot, imageUrl));

            Assert.Null(exception);
        }

        private static IFormFile CreateFile(byte[] content, string fileName)
            => new FormFile(new MemoryStream(content), 0, content.Length, "Image", fileName);
    }
}
