// Tests/CharleysNails.Web.Tests/Integration/IdentityValidationScriptsTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The Identity pages load their validation scripts from the Identity UI package's static
    /// files. A wrong path does not fail the page: the script 404s and client-side validation
    /// throws in the browser. These tests request every such script the login page points at.
    /// </summary>
    public class IdentityValidationScriptsTests
    {
        [Fact]
        public async Task LoginPageIdentityScriptsShouldAllExistInDevelopment()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var body = await client.GetStringAsync("/Identity/Account/Login");
            var scripts = Regex.Matches(body, "<script[^>]+src=\"(/Identity/lib/[^\"?]+)")
                .Select(m => m.Groups[1].Value)
                .Distinct()
                .ToList();

            Assert.NotEmpty(scripts);
            foreach (var script in scripts)
            {
                var response = await client.GetAsync(script);
                Assert.True(response.StatusCode == HttpStatusCode.OK, $"{script} returned {(int)response.StatusCode}");
            }
        }

        // The local copies the non-Development script tags fall back to when the CDN fails.
        [Theory]
        [InlineData("/Identity/lib/jquery-validation/dist/jquery.validate.min.js")]
        [InlineData("/Identity/lib/jquery-validation-unobtrusive/dist/jquery.validate.unobtrusive.min.js")]
        public async Task CdnFallbackScriptsShouldExist(string path)
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var response = await client.GetAsync(path);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // And the partial really does name this path as its fallback.
            var partial = await System.IO.File.ReadAllTextAsync(FindPartial());
            Assert.Contains("asp-fallback-src=\"~" + path + "\"", partial);
        }

        private static string FindPartial()
        {
            var dir = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "CharleysNails.sln")))
            {
                dir = dir.Parent;
            }

            Assert.NotNull(dir);
            return System.IO.Path.Combine(
                dir!.FullName, "Web", "CharleysNails.Web", "Areas", "Identity", "Pages", "_ValidationScriptsPartial.cshtml");
        }
    }
}
