// Tests/CharleysNails.Web.Tests/Integration/BlogPageTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Checks the public blog page against the seeded demo posts.
    /// </summary>
    public class BlogPageTests
    {
        [Fact]
        public async Task PublicBlogPagesShouldNotShowEmailAddresses()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var blog = await client.GetStringAsync("/BlogPosts");
            Assert.Contains("newsPostTitle", blog);
            Assert.DoesNotContain("@example.com", WithoutSalonAddress(blog));
            Assert.DoesNotContain("@example.com", WithoutSalonAddress(await client.GetStringAsync("/")));

            // The footer shows the salon's own address on every page. Any other address is a leak.
            static string WithoutSalonAddress(string html) => html.Replace("hello@example.com", string.Empty);
        }

        [Fact]
        public async Task PostLinksShouldOpenAPage()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var blog = await client.GetStringAsync("/BlogPosts");
            var info = Regex.Match(blog, "newsPostInfo.*?</ul>", RegexOptions.Singleline).Value;
            var links = Regex.Matches(info, "<a([^>]*)>").Select(m => m.Groups[1].Value).ToList();

            Assert.Equal(2, links.Count);
            foreach (var link in links)
            {
                var href = Regex.Match(link, "href=\"([^\"]+)\"").Groups[1].Value;
                Assert.NotEmpty(href);
                Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(href)).StatusCode);
            }
        }

        /// <summary>
        /// The originals are up to 2 MB each and the page shows every post's image, so one visit
        /// would use a large part of the hosting plan's daily data. If this fails for a new image,
        /// run <c>dotnet run tools/resize-blog-images.cs</c>.
        /// </summary>
        [Fact]
        public async Task ImagesShouldBeTheSmallerCopies()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var blog = await client.GetStringAsync("/BlogPosts");
            var images = Regex.Matches(blog, "<img[^>]*/Images/Blog/[^>]*>").Select(m => m.Value).ToList();

            Assert.Equal(10, images.Count);
            foreach (var image in images)
            {
                Assert.Contains("-320.webp 320w", image);
                Assert.Contains("sizes=", image);
                Assert.DoesNotMatch("\\.(png|jpe?g)", image);
            }

            var urls = images.SelectMany(x => Regex.Matches(x, "/Images/Blog/[^ \",]+").Select(m => m.Value)).Distinct();
            foreach (var url in urls)
            {
                var response = await client.GetAsync(url);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Equal("image/webp", response.Content.Headers.ContentType?.MediaType);
                Assert.InRange((await response.Content.ReadAsByteArrayAsync()).Length, 1, 250_000);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        [InlineData(999)]
        public async Task OutOfRangePageShouldStillShowAPost(int pageNumber)
        {
            using var factory = new TestWebApplicationFactory("Development");

            var response = await factory.CreateClient().GetAsync($"/BlogPosts?pageNumber={pageNumber}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("newsPostTitle", await response.Content.ReadAsStringAsync());
        }
    }
}
