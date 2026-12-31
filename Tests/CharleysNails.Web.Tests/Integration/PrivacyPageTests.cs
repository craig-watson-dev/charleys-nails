// Tests/CharleysNails.Web.Tests/Integration/PrivacyPageTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The demo and a normal site store different things, so the privacy policy has a version for each.
    /// </summary>
    public class PrivacyPageTests
    {
        private const string Url = "/Home/Privacy";

        [Fact]
        public async Task DemoPolicyShouldDescribeTheOutboxAndTheReset()
        {
            using var factory = new DemoWebApplicationFactory();
            var body = await GetPolicyAsync(factory.CreateClient());

            Assert.Contains("The Email Outbox", body, StringComparison.Ordinal);
            Assert.Contains("The Daily Reset", body, StringComparison.Ordinal);
            Assert.Contains("You can't create an account here", body, StringComparison.Ordinal);
            Assert.DoesNotContain("Brevo", body, StringComparison.Ordinal);
        }

        [Fact]
        public async Task NormalPolicyShouldDescribeAccountsAndRealEmail()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var body = await GetPolicyAsync(factory.CreateClient());

            Assert.Contains("Your name, email address and phone number", body, StringComparison.Ordinal);
            Assert.Contains("Brevo", body, StringComparison.Ordinal);
            Assert.Contains("href=\"/Identity/Account/Manage/PersonalData\"", body, StringComparison.Ordinal);
            Assert.DoesNotContain("demo", body, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BothPoliciesShouldSayWhereAssistantMessagesGo(bool isDemo)
        {
            using var factory = isDemo ? new DemoWebApplicationFactory() : new TestWebApplicationFactory("Production");
            var body = await GetPolicyAsync(factory.CreateClient());

            Assert.Contains("sent to an AI company called Anthropic", body, StringComparison.Ordinal);
            Assert.Contains("We don't store your message.", body, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task BothPoliciesShouldSayThatTheMapLoadsOnlyWhenOpened(bool isDemo)
        {
            using var factory = isDemo ? new DemoWebApplicationFactory() : new TestWebApplicationFactory("Production");
            var body = await GetPolicyAsync(factory.CreateClient());

            Assert.Contains("The map loads from Google only when you open it", body, StringComparison.Ordinal);
        }

        // Only the policy itself, without the banner, menus and footer around it.
        private static async Task<string> GetPolicyAsync(System.Net.Http.HttpClient client)
        {
            var html = WebUtility.HtmlDecode(await client.GetStringAsync(Url));
            var start = html.IndexOf("privacyPolicy", StringComparison.Ordinal);
            return html[start..html.IndexOf("Last updated", start, StringComparison.Ordinal)];
        }
    }
}
