// Tests/CharleysNails.Web.Tests/Integration/LoginLockoutTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Configurations;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Failed password attempts must count towards Identity lockout, so the login form
    /// cannot be used to guess passwords indefinitely.
    /// </summary>
    public class LoginLockoutTests
    {
        private const string Email = "lockout-test@example.com";
        private const string CorrectPassword = "Correct#Pass1";

        [Fact]
        public void IdentityOptionsShouldLockOutAfterFiveFailuresForFifteenMinutes()
        {
            var options = new IdentityOptions();

            IdentityOptionsProvider.GetIdentityOptions(options);

            Assert.True(options.Lockout.AllowedForNewUsers);
            Assert.Equal(5, options.Lockout.MaxFailedAccessAttempts);
            Assert.Equal(TimeSpan.FromMinutes(15), options.Lockout.DefaultLockoutTimeSpan);
        }

        [Fact]
        public async Task FiveWrongPasswordsShouldLockTheAccount()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            await CreateConfirmedUserAsync(factory);

            for (var attempt = 0; attempt < 5; attempt++)
            {
                await PostLoginAsync(client, "Wrong#Pass1");
            }

            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var user = await userManager.FindByEmailAsync(Email);

                Assert.True(await userManager.IsLockedOutAsync(user!), "Account was not locked after 5 failed logins.");
            }

            // While locked out, even the correct password is refused and sent to the Lockout page.
            var response = await PostLoginAsync(client, CorrectPassword);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("/Identity/Account/Lockout", response.Headers.Location!.OriginalString, StringComparison.OrdinalIgnoreCase);
        }

        private static async Task CreateConfirmedUserAsync(TestWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var result = await userManager.CreateAsync(
                new ApplicationUser { UserName = Email, Email = Email, EmailConfirmed = true, FirstName = "Lock" },
                CorrectPassword);

            Assert.True(result.Succeeded, string.Join("; ", result.Errors));
        }

        private static async Task<HttpResponseMessage> PostLoginAsync(HttpClient client, string password)
        {
            var page = await client.GetStringAsync("/Identity/Account/Login");
            var token = Regex.Match(page, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;

            Assert.False(string.IsNullOrEmpty(token), "Antiforgery token not found on the login page.");

            return await client.PostAsync(
                "/Identity/Account/Login",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["Input.Email"] = Email,
                    ["Input.Password"] = password,
                    ["Input.RememberMe"] = "false",
                    ["__RequestVerificationToken"] = token,
                }));
        }
    }
}
