// Tests/CharleysNails.Web.Tests/Integration/AccountEmailFlowTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Helpers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.WebUtilities;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Follows the links the account emails contain, so a link the receiving page cannot
    /// read fails here rather than in a customer's inbox.
    /// </summary>
    public class AccountEmailFlowTests
    {
        private const string Email = "flow-test@example.com";
        private const string NewEmail = "flow-test-new@example.com";

        [Fact]
        public async Task EmailChangeLinkShouldChangeTheEmail()
        {
            var emails = new CapturingEmailService();
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(emailService: emails);
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = await factory.SignInAsync(Email);

            await client.PostFormAsync(
                "/Identity/Account/Manage/Email",
                new Dictionary<string, string> { ["Input.NewEmail"] = NewEmail },
                handler: "ChangeEmail");
            await client.GetAsync(Assert.Single(emails.EmailChangeLinks));

            using var scope = factory.Services.CreateScope();
            var user = await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByIdAsync(userId);
            Assert.Equal(NewEmail, user!.Email);
            Assert.Equal(NewEmail, user.UserName);
        }

        [Fact]
        public async Task ResentConfirmationLinkShouldConfirmTheAccount()
        {
            var emails = new CapturingEmailService();
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(emailService: emails);
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName, emailConfirmed: false);
            var client = factory.CreateClient();

            Assert.Contains("/Identity/Account/ResendEmailConfirmation", await client.GetStringAsync("/Identity/Account/Login"));

            var response = await client.PostFormAsync(
                "/Identity/Account/ResendEmailConfirmation",
                new Dictionary<string, string> { ["Input.Email"] = Email });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            await client.GetAsync(Assert.Single(emails.ConfirmationLinks));

            using var scope = factory.Services.CreateScope();
            var user = await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByIdAsync(userId);
            Assert.True(user!.EmailConfirmed);
        }

        // The account may have been deleted, or an email app may have cut the link short.
        [Theory]
        [InlineData("ConfirmEmail", "no-such-user", "YWJj")]
        [InlineData("ConfirmEmail", null, "YWJj")]
        [InlineData("ConfirmEmail", null, "a")]
        [InlineData("ConfirmEmailChange", "no-such-user", "YWJj")]
        [InlineData("ConfirmEmailChange", null, "YWJj")]
        [InlineData("ConfirmEmailChange", null, "a")]
        public async Task ABadConfirmationLinkShouldExplainItselfOnANormalPage(string page, string? unknownUserId, string code)
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var userId = unknownUserId ?? await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName, emailConfirmed: false);

            var response = await factory.CreateClient().GetAsync(
                $"/Identity/Account/{page}?userId={userId}&email={NewEmail}&code={code}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains("This link is not valid. It may have expired or already been used.", html, StringComparison.Ordinal);
            Assert.Contains("alert-danger", html, StringComparison.Ordinal);
            Assert.Contains("siteHeaderContainer", html, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("")]
        [InlineData("?code=")]
        [InlineData("?code=a")]
        public async Task ABadResetLinkShouldExplainItselfInsteadOfShowingTheForm(string query)
        {
            using var factory = new TestWebApplicationFactory("Staging");

            var response = await factory.CreateClient().GetAsync("/Identity/Account/ResetPassword" + query);

            await AssertInvalidResetLinkAsync(response);
        }

        [Fact]
        public async Task AResetLinkShouldWorkOnceAndThenExplainThatItIsNotValid()
        {
            const string newPassword = "Changed#Password1";
            var emails = new CapturingEmailService();
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(emailService: emails);
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = factory.CreateClient();

            await client.PostFormAsync(
                "/Identity/Account/ForgotPassword",
                new Dictionary<string, string> { ["Input.Email"] = Email });
            var link = Assert.Single(emails.PasswordResetLinks);
            var form = new Dictionary<string, string>
            {
                ["Input.Email"] = Email,
                ["Input.Password"] = newPassword,
                ["Input.ConfirmPassword"] = newPassword,
                ["Input.Code"] = EmailLinkCode.Decode(QueryHelpers.ParseQuery(new Uri(link).Query)["code"].ToString())!,
            };

            // The first use changes the password; the second finds the link already used.
            await client.PostFormAsync(link, form);
            using (var scope = factory.Services.CreateScope())
            {
                var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                Assert.True(await users.CheckPasswordAsync((await users.FindByIdAsync(userId))!, newPassword));
            }

            await AssertInvalidResetLinkAsync(await client.PostFormAsync(link, form));
        }

        private static async Task AssertInvalidResetLinkAsync(HttpResponseMessage response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains("This link is not valid. It may have expired or already been used.", html, StringComparison.Ordinal);
            Assert.Contains("/Identity/Account/ForgotPassword", html, StringComparison.Ordinal);
            Assert.Contains("siteHeaderContainer", html, StringComparison.Ordinal);
            Assert.DoesNotContain("Input.Password", html, StringComparison.Ordinal);
        }
    }
}
