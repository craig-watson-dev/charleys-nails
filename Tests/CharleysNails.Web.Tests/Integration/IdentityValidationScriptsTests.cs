// Tests/CharleysNails.Web.Tests/Integration/IdentityValidationScriptsTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The browser libraries come from libman.json, and the Identity pages load validation from a
    /// CDN outside Development. A wrong path or version does not fail the page, only the scripts
    /// in the browser. The restored files are not in git, so these tests compare the script tags
    /// with libman.json rather than requesting the files.
    /// </summary>
    public class IdentityValidationScriptsTests
    {
        [Theory]
        [InlineData("Development")]
        [InlineData("Production")]
        public async Task LoginPageLibraryFilesShouldAllBeSuppliedByLibman(string environment)
        {
            using var factory = new TestWebApplicationFactory(environment);
            var client = factory.CreateClient(new() { BaseAddress = new("https://localhost") });

            var body = await client.GetStringAsync("/Identity/Account/Login");
            var paths = Regex.Matches(body, "/lib/[^\"?\\\\]+\\.(?:js|css)").Select(m => m.Value).Distinct().ToList();

            Assert.Contains(paths, x => x.Contains("/jquery-validation/"));
            Assert.All(paths, x => Assert.Contains(x, ReadLibman().Files));
            Assert.DoesNotContain("/Identity/lib/", body);
        }

        [Fact]
        public async Task CdnValidationScriptsShouldMatchLibmanVersionsAndHaveIntegrity()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient(new() { BaseAddress = new("https://localhost") });

            var body = await client.GetStringAsync("/Identity/Account/Login");
            var tags = Regex.Matches(body, "<script[^>]+src=\"https://cdn\\.jsdelivr\\.net/npm/(jquery[^/\"]*)/[^>]*>");

            Assert.Equal(2, tags.Count);
            Assert.All(tags, tag =>
            {
                Assert.Contains(tag.Groups[1].Value, ReadLibman().Libraries);
                Assert.Contains("integrity=\"sha384-", tag.Value);
            });
        }

        private static (List<string> Libraries, List<string> Files) ReadLibman()
        {
            var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "CharleysNails.sln")))
            {
                dir = dir.Parent;
            }

            Assert.NotNull(dir);
            using var json = JsonDocument.Parse(
                File.ReadAllText(Path.Combine(dir!.FullName, "Web", "CharleysNails.Web", "libman.json")));
            var libraries = json.RootElement.GetProperty("libraries").EnumerateArray().ToList();

            return (
                libraries.Select(x => x.GetProperty("library").GetString()!).ToList(),
                libraries.SelectMany(x => x.GetProperty("files").EnumerateArray().Select(f =>
                    x.GetProperty("destination").GetString()!.Replace("wwwroot", string.Empty) + f.GetString())).ToList());
        }
    }
}
