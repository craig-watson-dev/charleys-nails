// Tests/CharleysNails.Web.Tests/Integration/PlaceholderPageTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Shop, Design and Settings only say "Coming soon!", so no menu links to them
    /// and their addresses lead to the home page.
    /// Remove a page from these tests when it gets real content and a link.
    /// </summary>
    public class PlaceholderPageTests
    {
        private static readonly string[] Pages = { "/Shop", "/Design", "/Settings" };

        [Theory]
        [InlineData(null)]
        [InlineData(GlobalConstants.CustomerRoleName)]
        [InlineData(GlobalConstants.AdministratorRoleName)]
        public async Task MenusShouldNotLinkToPlaceholderPages(string? role)
        {
            const string email = "menu-test@example.com";
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();
            if (role != null)
            {
                await factory.CreateUserAsync(email, role);
                client = await factory.SignInAsync(email);
            }

            AssertNoPlaceholderLinks(await client.GetStringAsync("/"));
        }

        [Theory]
        [InlineData("ServerError.html")]
        [InlineData("DemoWaking.html")]
        public async Task StaticPagesShouldNotLinkToPlaceholderPages(string file)
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var root = factory.Services.GetRequiredService<IWebHostEnvironment>().ContentRootPath;

            AssertNoPlaceholderLinks(await File.ReadAllTextAsync(Path.Combine(root, "Errors", file)));
        }

        [Fact]
        public async Task PlaceholderPagesShouldRedirectToTheHomePage()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            foreach (var page in Pages)
            {
                var response = await client.GetAsync(page);

                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
                Assert.Equal("/", response.Headers.Location?.OriginalString);
            }
        }

        private static void AssertNoPlaceholderLinks(string html)
        {
            Assert.Contains("href=\"/Services\"", html, StringComparison.Ordinal);
            foreach (var page in Pages)
            {
                Assert.DoesNotContain($"href=\"{page}", html, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
