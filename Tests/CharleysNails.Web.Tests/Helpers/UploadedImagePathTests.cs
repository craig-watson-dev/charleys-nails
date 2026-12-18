// Tests/CharleysNails.Web.Tests/Helpers/UploadedImagePathTests.cs

namespace CharleysNails.Web.Tests.Helpers
{
    using System.IO;

    using CharleysNails.Web.Helpers;
    using Xunit;

    public class UploadedImagePathTests
    {
        private static readonly string WebRoot = Path.Combine(Path.GetTempPath(), "cn-webroot");

        [Fact]
        public void UploadsFolderMatchesTheUrlPrefixIncludingCase()
        {
            // "/Images/Uploads/" -> "Images/Uploads": the folder on disk must spell it the same way.
            var fromUrl = UploadedImagePath.UrlPrefix.Trim('/').Split('/');
            var folder = UploadedImagePath.GetUploadsFolder(WebRoot);
            var fromFolder = Path.GetRelativePath(WebRoot, folder)
                .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            Assert.Equal(fromUrl, fromFolder);
        }

        [Fact]
        public void PlainUploadedFileResolvesInsideUploadsFolder()
        {
            var ok = UploadedImagePath.TryResolve(WebRoot, "/Images/Uploads/abc123.png", out var path);

            Assert.True(ok);
            Assert.Equal(
                Path.GetFullPath(Path.Combine(WebRoot, "Images", "Uploads", "abc123.png")),
                path);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("/Images/Uploads/")]
        [InlineData("/Images/Uploads/.")]
        [InlineData("/Images/Uploads/..")]
        [InlineData("/Images/Uploads/../../appsettings.json")]
        [InlineData("/Images/Uploads/../../../secret.txt")]
        [InlineData("/Images/Uploads/..\\..\\appsettings.json")]
        [InlineData("/Images/Uploads/sub/abc.png")]
        [InlineData("/Images/Uploads//etc/passwd")]
        [InlineData("/Images/Uploads/C:\\Windows\\win.ini")]
        [InlineData("/Images/Service/Hero/hero1600-manicure.jpg")]
        [InlineData("C:\\Windows\\win.ini")]
        [InlineData("/images/uploads/abc123.png")]
        public void UnsafeOrForeignUrlsAreRejected(string? imageUrl)
        {
            var ok = UploadedImagePath.TryResolve(WebRoot, imageUrl, out var path);

            Assert.False(ok);
            Assert.Null(path);
        }
    }
}
