// Tests/CharleysNails.Web.Tests/Integration/DevLoginPanelTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Regression guard: the seeded-accounts quick-login panel on the login page embeds the
    /// shared seed password, so it must only ever render in Development. It is already gated
    /// by Environment.IsDevelopment(); these tests pass before and after by design and exist
    /// to stop that gate being removed.
    /// </summary>
    public class DevLoginPanelTests
    {
        [Theory]
        [InlineData("Staging")]
        [InlineData("Production")]
        public async Task LoginPageShouldNotRenderDevPanelOutsideDevelopment(string environment)
        {
            using var factory = new TestWebApplicationFactory(environment);
            var body = await factory.CreateClient().GetStringAsync("/Identity/Account/Login");

            Assert.DoesNotContain("dev-panel", body);
            Assert.DoesNotContain("data-pw", body);
            Assert.DoesNotContain(TestWebApplicationFactory.SeedPassword, body);
            Assert.DoesNotContain("dev-login", body);
        }

        [Fact]
        public async Task LoginPageShouldRenderDevPanelInDevelopment()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var body = await factory.CreateClient().GetStringAsync("/Identity/Account/Login");

            Assert.Contains("id=\"dev-panel\"", body);
        }
    }
}
