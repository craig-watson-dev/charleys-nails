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
            Assert.DoesNotContain("@example.com", blog);
            Assert.DoesNotContain("@example.com", await client.GetStringAsync("/"));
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
