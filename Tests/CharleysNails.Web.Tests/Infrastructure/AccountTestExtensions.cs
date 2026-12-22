// Tests/CharleysNails.Web.Tests/Infrastructure/AccountTestExtensions.cs
namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Services.Messaging;
    using CharleysNails.Web.Tests.Fakes;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Xunit;

    /// <summary>
    /// Helpers for tests that sign in and submit forms through the real pipeline.
    /// </summary>
    public static class AccountTestExtensions
    {
        public const string Password = "Correct#Pass1";

        public static WebApplicationFactory<Program> WithServices(
            this TestWebApplicationFactory factory,
            IEmailService? emailService = null,
            ISystemClock? clock = null)
            => factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                if (emailService != null)
                {
                    services.RemoveAll<IEmailService>();
                    services.AddSingleton(emailService);
                }

                if (clock != null)
                {
                    services.RemoveAll<ISystemClock>();
                    services.AddSingleton(clock);
                }
            }));

        public static async Task<string> CreateUserAsync(
            this WebApplicationFactory<Program> factory,
            string email,
            string roleName,
            bool emailConfirmed = true)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = emailConfirmed,
                FirstName = "Casey",
                LastName = "Customer",
                PhoneNumber = "555-0123",
            };

            Assert.True((await userManager.CreateAsync(user, Password)).Succeeded);
            Assert.True((await userManager.AddToRoleAsync(user, roleName)).Succeeded);
            return user.Id;
        }

        public static async Task<HttpClient> SignInAsync(this WebApplicationFactory<Program> factory, string email)
        {
            var client = factory.CreateClient();
            var response = await client.PostFormAsync(
                "/Identity/Account/Login",
                new Dictionary<string, string>
                {
                    ["Input.Email"] = email,
                    ["Input.Password"] = Password,
                    ["Input.RememberMe"] = "false",
                });

            Assert.DoesNotContain("/Account/Login", response.RequestMessage!.RequestUri!.ToString(), StringComparison.Ordinal);
            return client;
        }

        public static async Task<HttpResponseMessage> PostFormAsync(
            this HttpClient client,
            string pageUrl,
            Dictionary<string, string> fields,
            string? handler = null)
        {
            var page = await client.GetStringAsync(pageUrl);
            var token = Regex.Match(page, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(token), "Antiforgery token not found on " + pageUrl);

            var form = fields.Append(new KeyValuePair<string, string>("__RequestVerificationToken", token));
            var postUrl = handler == null ? pageUrl : pageUrl + "?handler=" + handler;
            return await client.PostAsync(postUrl, new FormUrlEncodedContent(form));
        }
    }
}
