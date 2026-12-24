// Tests/CharleysNails.Web.Tests/Integration/DownloadPersonalDataTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Xunit;

    /// <summary>
    /// The personal data download is JSON that a person can also read.
    /// </summary>
    public class DownloadPersonalDataTests
    {
        private const string Email = "casey+nails@example.com";

        [Fact]
        public async Task DownloadShouldBeReadableJson()
        {
            using var response = await DownloadAsync();
            var json = (await response.Content.ReadAsStringAsync()).ReplaceLineEndings("\n");

            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
            Assert.Equal("CharleysNails-PersonalData-2040-01-02.json", response.Content.Headers.ContentDisposition?.FileName);
            Assert.Equal(
                """
                {
                  "Username": "casey+nails@example.com",
                  "Email": "casey+nails@example.com",
                  "Email confirmed": "Yes",
                  "Phone number": "555-0123",
                  "Phone number confirmed": "No",
                  "Two-factor enabled": "No"
                }
                """.ReplaceLineEndings("\n"),
                json);
        }

        // The labels are listed by hand, so a personal data property added later could be missed.
        [Fact]
        public async Task DownloadShouldIncludeEveryPersonalDataPropertyExceptTheId()
        {
            using var response = await DownloadAsync();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

            var expected = typeof(ApplicationUser).GetProperties()
                .Count(x => Attribute.IsDefined(x, typeof(PersonalDataAttribute)) && x.Name != nameof(ApplicationUser.Id));

            Assert.Equal(expected, json.RootElement.EnumerateObject().Count());
        }

        private static async Task<HttpResponseMessage> DownloadAsync()
        {
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(clock: new FakeClock(new DateTimeOffset(2040, 1, 2, 12, 0, 0, TimeSpan.Zero)));
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = await factory.SignInAsync(Email);

            var response = await client.PostWithTokenAsync("/Identity/Account/Manage/DownloadPersonalData");
            response.EnsureSuccessStatusCode();
            await response.Content.LoadIntoBufferAsync();
            return response;
        }
    }
}
