// Tests/CharleysNails.Web.Tests/Integration/BlogPageTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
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

        [Fact]
        public async Task ThePublishDateShouldShowInThePostAndTheSidebar()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Publish dates are stored in Pacific time, so an evening one must not move to the next day.
                foreach (var post in await db.BlogPosts.ToListAsync())
                {
                    post.CreatedOn = new DateTime(2040, 2, 1, 0, 0, 0, DateTimeKind.Utc);
                    post.PublishedOn = new DateTime(2040, 1, 5, 22, 30, 0);
                }

                await db.SaveChangesAsync();
            }

            var blog = await client.GetStringAsync("/BlogPosts");

            foreach (var section in new[] { "newsPostInfo", "latestPostInfo" })
            {
                var info = Regex.Match(blog, section + ".*?</ul>", RegexOptions.Singleline).Value;
                Assert.Matches(">Thursday, 5 January 2040</", info);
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
