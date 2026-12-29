// Tests/CharleysNails.Web.Tests/Integration/LibraryFilesTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The browser libraries are in wwwroot/lib. A wrong path does not fail the page, only the
    /// scripts in the browser, so these tests request every library file that a page uses.
    /// </summary>
    public class LibraryFilesTests
    {
        [Theory]
        [InlineData("Development")]
        [InlineData("Staging")]
        public async Task EveryPageShouldLoadItsScriptsFromTheSite(string environment)
        {
            using var factory = new TestWebApplicationFactory(environment);
            await factory.CreateUserAsync("libraries-customer@example.com", GlobalConstants.CustomerRoleName);
            await factory.CreateUserAsync("libraries-manager@example.com", GlobalConstants.SalonManagerRoleName);
            var visitor = factory.CreateClient();
            var customer = await factory.SignInAsync("libraries-customer@example.com");
            var manager = await factory.SignInAsync("libraries-manager@example.com");

            await CheckAsync(visitor, "/", "/jquery/");
            await CheckAsync(visitor, "/Identity/Account/Login", "/jquery-validation-unobtrusive/");
            await CheckAsync(visitor, "/Services", "/tom-select/");
            await CheckAsync(visitor, "/Services", "/flatpickr/");
            await CheckAsync(customer, "/Identity/Account/Manage/EnableAuthenticator", "/qrcodejs/");
            await CheckAsync(manager, "/Staff/Dashboard", "/chart.js/");
        }

        private static async Task CheckAsync(HttpClient client, string page, string expectedLibrary)
        {
            var body = await client.GetStringAsync(page);
            var files = Regex.Matches(body, "(?:src|href)=\"(/lib/[^\"]+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();

            Assert.Contains(files, x => x.StartsWith("/lib" + expectedLibrary, System.StringComparison.Ordinal));
            Assert.DoesNotMatch("<script[^>]+src=\"(?:https?:)?//", body);
            Assert.DoesNotContain("jsdelivr", body);
            foreach (var file in files)
            {
                Assert.True((await client.GetAsync(file)).StatusCode == HttpStatusCode.OK, $"{file} on {page} was not found");
            }
        }
    }
}
