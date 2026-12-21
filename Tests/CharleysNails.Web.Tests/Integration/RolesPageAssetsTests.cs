// Tests/CharleysNails.Web.Tests/Integration/RolesPageAssetsTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The roles page keeps its styles and script in static files. A wrong path (or wrong
    /// case on a case-sensitive host) does not fail the page: the file 404s and the page
    /// renders unstyled with dead buttons. These tests request each file the view names.
    /// </summary>
    public class RolesPageAssetsTests
    {
        [Theory]
        [InlineData("/css/RolesIndex.css", "<link rel=\"stylesheet\" href=\"~/css/RolesIndex.css\"")]
        [InlineData("/js/roles-index.js", "<script src=\"~/js/roles-index.js\"")]
        public async Task RolesIndexAssetShouldExistAndBeReferencedByTheView(string path, string expectedTag)
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var response = await client.GetAsync(path);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotEmpty(await response.Content.ReadAsStringAsync());

            var view = await File.ReadAllTextAsync(FindRolesIndexView());
            Assert.Contains(expectedTag, view);
            Assert.DoesNotContain("<style", view);
        }

        private static string FindRolesIndexView()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "CharleysNails.sln")))
            {
                dir = dir.Parent;
            }

            Assert.NotNull(dir);
            return Path.Combine(
                dir!.FullName, "Web", "CharleysNails.Web", "Areas", "Administration", "Views", "Roles", "Index.cshtml");
        }
    }
}
