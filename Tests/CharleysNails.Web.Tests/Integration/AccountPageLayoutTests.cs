// Tests/CharleysNails.Web.Tests/Integration/AccountPageLayoutTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The account pages show their title only in the banner, share the Login form's centred
    /// column, and show each validation message once.
    /// </summary>
    public class AccountPageLayoutTests
    {
        private const string AccountUrl = "/Identity/Account/";

        [Theory]
        [InlineData("AccessDenied")]
        [InlineData("ConfirmEmail?userId=x&code=YWJj")]
        [InlineData("ForgotPassword")]
        [InlineData("ForgotPasswordConfirmation")]
        [InlineData("Lockout")]
        [InlineData("Register")]
        [InlineData("RegisterConfirmation?email=customer@example.com")]
        [InlineData("ResendEmailConfirmation")]
        [InlineData("ResetPassword?code=YWJj")]
        [InlineData("ResetPasswordConfirmation")]
        public async Task SignedOutPagesShouldBeCentredWithOneTitle(string page)
        {
            using var factory = new TestWebApplicationFactory("Production");
            await factory.CreateUserAsync("customer@example.com", GlobalConstants.CustomerRoleName);
            var body = await factory.CreateClient().GetStringAsync(AccountUrl + page);

            AssertOneTitle(body, page);
            Assert.Contains("login-form-column", body, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ManagePagesShouldHaveOneTitle()
        {
            const string Email = "customer@example.com";
            using var factory = new TestWebApplicationFactory("Production");
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = await factory.SignInAsync(Email);

            foreach (var page in new[]
            {
                "Index", "Email", "ChangePassword", "PersonalData", "DeletePersonalData", "DownloadPersonalData",
                "TwoFactorAuthentication", "EnableAuthenticator", "ResetAuthenticator",
            })
            {
                AssertOneTitle(await client.GetStringAsync(AccountUrl + "Manage/" + page), page);
            }
        }

        [Theory]
        [InlineData("Login")]
        [InlineData("ForgotPassword")]
        [InlineData("ResendEmailConfirmation")]
        [InlineData("Register")]
        [InlineData("ResetPassword?code=YWJj")]
        public async Task ARequiredEmailMessageShouldAppearOnce(string page)
        {
            using var factory = new TestWebApplicationFactory("Production");
            var response = await factory.CreateClient().PostFormAsync(
                AccountUrl + page,
                new Dictionary<string, string> { ["Input.Email"] = string.Empty });
            var body = await response.Content.ReadAsStringAsync();

            Assert.Single(Regex.Matches(body, ">The Email field is required\\.<"));

            // With this attribute the browser would copy every field's message into the summary.
            Assert.DoesNotContain("data-valmsg-summary", body, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFailedLoginShouldStillSayWhy()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var response = await factory.CreateClient().PostFormAsync(
                AccountUrl + "Login",
                new Dictionary<string, string>
                {
                    ["Input.Email"] = "nobody@example.com",
                    ["Input.Password"] = "Wrong#Passw0rd!",
                    ["Input.RememberMe"] = "false",
                });

            Assert.Contains("Invalid login attempt.", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheHeaderAndFooterShouldUseTheSameLogo()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var body = await factory.CreateClient().GetStringAsync("/");

            var logos = Regex.Matches(body, "<a class=\"brandLink\".*?</a>", RegexOptions.Singleline);
            Assert.Equal(2, logos.Count);
            Assert.Equal(logos[0].Value, logos[1].Value);
        }

        private static void AssertOneTitle(string body, string page)
        {
            var title = Regex.Match(body, "<div class=\"heading-banner\">\\s*<h1>(.*?)</h1>").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(title), page + " has no banner title");

            var headings = Regex.Matches(body, "<h[1-6][^>]*>\\s*(.*?)\\s*</h[1-6]>");
            Assert.True(
                Count(headings, WebUtility.HtmlDecode(title)) == 1,
                page + " repeats its title");
        }

        private static int Count(MatchCollection headings, string title)
        {
            var count = 0;
            foreach (Match heading in headings)
            {
                count += WebUtility.HtmlDecode(heading.Groups[1].Value) == title ? 1 : 0;
            }

            return count;
        }
    }
}
