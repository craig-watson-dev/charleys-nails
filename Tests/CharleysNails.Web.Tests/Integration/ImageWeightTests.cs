// Tests/CharleysNails.Web.Tests/Integration/ImageWeightTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Pages should use the smaller copies of images. The originals are up to 2.6 MB each, so a few
    /// visits would use the hosting plan's daily data. If a test fails for a new image, add it to
    /// <c>tools/resize-images.cs</c> if needed, and run <c>dotnet run tools/resize-images.cs</c>.
    /// </summary>
    public class ImageWeightTests
    {
        // The home page shows the butterfly, the four services and four blog posts. A blog post is
        // shown large, and again in the list of all nine.
        [Theory]
        [InlineData("/", null, 9)]
        [InlineData("/Services", null, 4)]
        [InlineData("/BlogPosts", null, 10)]
        [InlineData("/Staff/SalonServices", GlobalConstants.AdministratorRoleName, 4)]
        [InlineData("/Staff/Blogs", GlobalConstants.AdministratorRoleName, 9)]
        [InlineData("/Staff/Salons/Edit", GlobalConstants.AdministratorRoleName, 1)]
        public async Task ImagesShouldBeTheSmallerCopies(string page, string? role, int count)
        {
            const string email = "image-test@example.com";
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();
            if (role != null)
            {
                await factory.CreateUserAsync(email, role);
                client = await factory.SignInAsync(email);
            }

            var html = await client.GetStringAsync(page);
            var images = Regex.Matches(html, "<img[^>]*/Images/[^>]*>").Select(m => m.Value).ToList();

            Assert.Equal(count, images.Count);
            foreach (var image in images)
            {
                Assert.Contains("-320.webp 320w", image);
                Assert.Contains("sizes=", image);
                Assert.DoesNotMatch("\\.(png|jpe?g)", image);
            }

            var urls = images.SelectMany(x => Regex.Matches(x, "/Images/[^ \",]+").Select(m => m.Value)).Distinct();
            foreach (var url in urls)
            {
                var response = await client.GetAsync(url);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Equal("image/webp", response.Content.Headers.ContentType?.MediaType);
                Assert.InRange((await response.Content.ReadAsByteArrayAsync()).Length, 1, 250_000);
            }
        }
    }
}
