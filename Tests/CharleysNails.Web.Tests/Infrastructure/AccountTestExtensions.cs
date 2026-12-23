// Tests/CharleysNails.Web.Tests/Infrastructure/AccountTestExtensions.cs
namespace CharleysNails.Web.Tests.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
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

        public static async Task<HttpClient> SignInAsync(
            this WebApplicationFactory<Program> factory,
            string email,
            string password = Password)
        {
            var client = factory.CreateClient();
            var response = await client.PostFormAsync(
                "/Identity/Account/Login",
                new Dictionary<string, string>
                {
                    ["Input.Email"] = email,
                    ["Input.Password"] = password,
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

        /// <summary>
        /// Posts straight to an address, without first loading the page that has the form, and
        /// optionally with a PNG attached as the Image field.
        /// </summary>
        public static async Task<HttpResponseMessage> PostWithTokenAsync(
            this HttpClient client,
            string url,
            Dictionary<string, string>? fields = null,
            int imageBytes = 0)
        {
            const string AnyFormPage = "/Identity/Account/ForgotPassword";
            var page = await client.GetStringAsync(AnyFormPage);
            var token = Regex.Match(page, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(token), "Antiforgery token not found on " + AnyFormPage);

            using var form = new MultipartFormDataContent { { new StringContent(token), "__RequestVerificationToken" } };
            foreach (var (name, value) in fields ?? new Dictionary<string, string>())
            {
                form.Add(new StringContent(value), name);
            }

            if (imageBytes > 0)
            {
                var bytes = new byte[imageBytes];
                new byte[] { 0x89, 0x50, 0x4E, 0x47 }.CopyTo(bytes, 0);
                var image = new ByteArrayContent(bytes);
                image.Headers.ContentType = new MediaTypeHeaderValue("image/png");
                form.Add(image, "Image", "test.png");
            }

            return await client.PostAsync(url, form);
        }
    }
}
