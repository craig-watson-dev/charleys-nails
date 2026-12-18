// Tests/CharleysNails.Web.Tests/Integration/ErrorPageTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Non-404 status codes are re-executed through HomeController.Error(int), which renders
    /// Views/Shared/Error.cshtml without a model. A "commented-out" HTML block in that view
    /// still ran Razor code against the null model, so every such page crashed. (404s use the
    /// separate Error404 action and were never affected.)
    /// </summary>
    public class ErrorPageTests
    {
        private const string ErrorText = "An error occurred while processing your request.";

        // Requests the exact endpoint UseStatusCodePagesWithReExecute("/Home/Error/{0}")
        // re-executes into for a failed GET request.
        [Theory]
        [InlineData("Staging", 400)]
        [InlineData("Staging", 403)]
        [InlineData("Staging", 500)]
        [InlineData("Development", 400)]
        public async Task StatusCodeErrorPageShouldRender(string environment, int code)
        {
            using var factory = new TestWebApplicationFactory(environment);
            var client = factory.CreateClient();

            var response = await client.GetAsync($"/Home/Error/{code}");
            var body = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK && body.Contains(ErrorText, System.StringComparison.Ordinal),
                $"Expected the generic error page, got {(int)response.StatusCode}: {Summarize(body)}");
        }

        [Fact]
        public async Task StatusCodeErrorPageShouldNotLeakTheRequestIdInMarkup()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();

            var body = await (await client.GetAsync("/Home/Error/400")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("Request ID:", body);
            Assert.DoesNotContain("Development Mode", body);
        }

        [Fact]
        public async Task UnknownUrlShouldStillRenderThe404Page()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();

            var response = await client.GetAsync("/this-page-does-not-exist");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("<h2>404</h2>", await response.Content.ReadAsStringAsync());
        }

        private static string Summarize(string html)
            => string.Join(
                " | ",
                Regex.Matches(html, "<(title|h1|h2)[^>]*>(.*?)</\\1>").Select(m => m.Value));
    }
}
