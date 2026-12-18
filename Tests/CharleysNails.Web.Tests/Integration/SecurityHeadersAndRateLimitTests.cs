// Tests/CharleysNails.Web.Tests/Integration/SecurityHeadersAndRateLimitTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Web.Helpers;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Every response carries the baseline security headers, and the anonymous slot-lookup
    /// endpoints stop answering once a client exceeds the per-minute limit.
    /// </summary>
    public class SecurityHeadersAndRateLimitTests
    {
        private const string SlotsUrl = "/Services/AvailableSlots?date=2030-01-07&serviceId=1";

        [Theory]
        [InlineData("/")]
        [InlineData("/Identity/Account/Login")]
        [InlineData("/css/site.css")]
        public async Task ResponsesShouldCarrySecurityHeaders(string url)
        {
            using var factory = new TestWebApplicationFactory("Production");

            var response = await factory.CreateClient().GetAsync(url);

            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Equal("SAMEORIGIN", response.Headers.GetValues("X-Frame-Options").Single());
            Assert.Equal(
                "strict-origin-when-cross-origin",
                response.Headers.GetValues("Referrer-Policy").Single());
        }

        [Fact]
        public async Task SlotLookupsShouldBeRejectedOverTheLimit()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient();

            for (var i = 0; i < RateLimitPolicies.AvailabilityPermitsPerMinute; i++)
            {
                var allowed = await client.GetAsync(SlotsUrl);
                Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
            }

            var rejected = await client.GetAsync(SlotsUrl);

            Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        }

        [Fact]
        public async Task OrdinaryPagesShouldNotBeRateLimited()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient();

            for (var i = 0; i < RateLimitPolicies.AvailabilityPermitsPerMinute + 5; i++)
            {
                var response = await client.GetAsync("/Home/Privacy");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }
    }
}
