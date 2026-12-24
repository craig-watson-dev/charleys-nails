// Tests/CharleysNails.Web.Tests/Integration/ManagePagesTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Every account page can be opened by address, whatever state the account is in.
    /// </summary>
    public class ManagePagesTests
    {
        private const string ManageUrl = "/Identity/Account/Manage/";
        private const string TwoFactorUrl = ManageUrl + "TwoFactorAuthentication";
        private const string DemoNote = "Two-factor sign-in works on real accounts. It's turned off for shared demo accounts so visitors can't lock each other out.";

        private static readonly string[] OtherPages =
        {
            "Index", "Email", "ChangePassword", "SetPassword", "PersonalData",
            "DeletePersonalData", "DownloadPersonalData", "ExternalLogins",
        };

        private static readonly string[] TwoFactorPages =
        {
            "TwoFactorAuthentication", "EnableAuthenticator", "Disable2fa",
            "ResetAuthenticator", "GenerateRecoveryCodes", "ShowRecoveryCodes",
        };

        [Theory]
        [InlineData(SeedAccounts.DemoAdminEmail)]
        [InlineData("manager@example.com")]
        [InlineData("casey.customer@example.com")]
        public async Task DemoAccountsShouldSeeTheTwoFactorPageWithItsActionsDisabled(string email)
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(email, TestWebApplicationFactory.SeedPassword);

            foreach (var page in OtherPages)
            {
                Assert.True((await client.GetAsync(ManageUrl + page)).StatusCode == HttpStatusCode.OK, page);
            }

            foreach (var page in TwoFactorPages)
            {
                var response = await client.GetAsync(ManageUrl + page);
                var body = await response.Content.ReadAsStringAsync();

                Assert.True(response.StatusCode == HttpStatusCode.OK, $"{page} returned {response.StatusCode}");
                Assert.Equal(TwoFactorUrl, response.RequestMessage!.RequestUri!.AbsolutePath);
                Assert.Contains(DemoNote, body, StringComparison.Ordinal);
                Assert.Contains("<strong id=\"two-factor-status\">off</strong>", body, StringComparison.Ordinal);
                Assert.Matches("<button [^>]*disabled>Add authenticator app</button>", body);
                Assert.Matches("<button [^>]*disabled>Reset recovery codes</button>", body);

                // Nothing on the page leads to a 2FA action.
                Assert.DoesNotMatch("(EnableAuthenticator|Disable2fa|ResetAuthenticator|GenerateRecoveryCodes)\"", body);
            }
        }

        [Fact]
        public async Task TheOwnerShouldStillBeAbleToSetUpTwoFactorInDemoMode()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.AdminEmail, DemoWebApplicationFactory.AdminPassword);

            var overview = await client.GetStringAsync(TwoFactorUrl);
            var setup = await client.GetAsync(ManageUrl + "EnableAuthenticator");

            Assert.Matches("<a [^>]*href=\"" + ManageUrl + "EnableAuthenticator\"[^>]*>Add authenticator app</a>", overview);
            Assert.DoesNotContain(DemoNote, overview, StringComparison.Ordinal);
            Assert.Equal(ManageUrl + "EnableAuthenticator", setup.RequestMessage!.RequestUri!.AbsolutePath);
        }

        // These two threw an exception for anyone without two-factor authentication.
        [Theory]
        [InlineData("Disable2fa")]
        [InlineData("GenerateRecoveryCodes")]
        public async Task PagesThatNeedTwoFactorShouldGoToTheOverviewWhenItIsOff(string page)
        {
            const string Email = "customer@example.com";
            using var factory = new TestWebApplicationFactory("Production");
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = await factory.SignInAsync(Email);

            var response = await client.GetAsync(ManageUrl + page);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(TwoFactorUrl, response.RequestMessage!.RequestUri!.AbsolutePath);
        }
    }
}
