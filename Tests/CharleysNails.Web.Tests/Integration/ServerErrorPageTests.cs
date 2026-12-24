// Tests/CharleysNails.Web.Tests/Integration/ServerErrorPageTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Errors;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The page for unhandled exceptions must not depend on anything that can fail. It used to
    /// use the site layout, which reads the signed-in user from the database, so a database
    /// failure broke the error page too and visitors saw the browser's own error page.
    /// </summary>
    public class ServerErrorPageTests
    {
        private const string Heading = "Something Went Wrong!";
        private const string FailureText = "Simulated database failure";

        [Fact]
        public async Task ErrorPageShouldRenderForASignedInUserWhenTheDatabaseFails()
        {
            var database = new FailingDatabase();
            using var root = new DemoWebApplicationFactory();
            using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.ConfigureDbContext<ApplicationDbContext>(options => options.AddInterceptors(database))));
            var client = await factory.SignInAsync("manager@example.com", TestWebApplicationFactory.SeedPassword);

            database.IsFailing = true;

            foreach (var url in new[] { "/", "/Identity/Account/Manage/TwoFactorAuthentication", "/no-such-page" })
            {
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                Assert.True(response.StatusCode == HttpStatusCode.InternalServerError, $"{url} returned {response.StatusCode}");
                Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
                Assert.Contains(Heading, body, StringComparison.Ordinal);
                Assert.Contains("brandLinkText", body, StringComparison.Ordinal);
                Assert.DoesNotContain(FailureText, body, StringComparison.Ordinal);
            }
        }

        // The page is plain HTML, so nothing else would notice a renamed stylesheet or address.
        [Theory]
        [InlineData("ServerError.html", Heading)]
        [InlineData("DemoWaking.html", "The demo is waking up")]
        public async Task EveryLinkOnTheStaticPagesShouldWork(string fileName, string expectedText)
        {
            using var page = typeof(ServerErrorPage).Assembly.GetManifestResourceStream("CharleysNails.Web.Errors." + fileName)!;
            using var reader = new StreamReader(page);
            var body = await reader.ReadToEndAsync();

            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient();

            Assert.Contains(expectedText, body, StringComparison.Ordinal);
            var urls = Regex.Matches(body, "(?:href|src)=\"([^\"]+)\"").Select(x => x.Groups[1].Value).Distinct().ToList();
            Assert.True(urls.Count > 10, "Expected stylesheets and navigation links");

            foreach (var url in urls)
            {
                var status = (await client.GetAsync(url)).StatusCode;
                Assert.True(status == HttpStatusCode.OK, $"{url} returned {status}");
            }
        }

        // Fails every query that returns an entity, once switched on.
        private sealed class FailingDatabase : IMaterializationInterceptor
        {
            public bool IsFailing { get; set; }

            public InterceptionResult<object> CreatingInstance(
                MaterializationInterceptionData materializationData,
                InterceptionResult<object> result)
                => this.IsFailing ? throw new InvalidOperationException(FailureText) : result;
        }
    }
}
