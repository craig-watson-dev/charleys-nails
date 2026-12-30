// Tests/CharleysNails.Web.Tests/Integration/BookingLinkTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Booking links open the form on the Services page. Appointments/MakeAnAppointment no longer exists.
    /// </summary>
    public class BookingLinkTests
    {
        private const string OldAction = "MakeAnAppointment";

        [Fact]
        public async Task TheHomePageShouldLinkEachServiceToTheBookingForm()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var client = factory.CreateClient();

            var home = WebUtility.HtmlDecode(await client.GetStringAsync("/"));
            var services = await client.GetStringAsync("/Services");

            Assert.DoesNotContain(OldAction, home, StringComparison.OrdinalIgnoreCase);
            var linked = Regex.Matches(home, "href=\"/Services\\?openBooking=true&serviceId=(\\d+)\"").Select(x => x.Groups[1].Value);
            var offered = Regex.Matches(services, "<option value=\"(\\d+)\"").Select(x => x.Groups[1].Value).ToList();
            Assert.NotEmpty(offered);
            Assert.Equal(offered.Order(), linked.Order());
        }

        // They log in when they submit the form.
        [Fact]
        public async Task SignedOutVisitorsShouldHaveABookNowButtonOnEachCard()
        {
            using var factory = new TestWebApplicationFactory("Development");

            var page = await factory.CreateClient().GetStringAsync("/Services");

            var cards = Regex.Matches(page, "class=\"tileCard\"\\s+data-service-id=\"(\\d+)\"").Select(x => x.Groups[1].Value).ToList();
            var buttons = Regex.Matches(page, "bookNowBtn\"\\s+data-service-id=\"(\\d+)\"").Select(x => x.Groups[1].Value);
            Assert.NotEmpty(cards);
            Assert.Equal(cards, buttons);
        }

        // Also covers pages and parts that no test opens.
        [Fact]
        public void NoPageShouldLinkToTheOldBookingPage()
        {
            using var factory = new TestWebApplicationFactory("Development");
            var root = factory.Services.GetRequiredService<IWebHostEnvironment>().ContentRootPath;
            var files = new[] { "Areas", "Errors", "Views", Path.Combine("wwwroot", "js") }
                .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*", SearchOption.AllDirectories))
                .Where(file => Path.GetExtension(file) is ".cshtml" or ".html" or ".js")
                .ToList();

            Assert.Contains(files, file => file.EndsWith(Path.Combine("PastAppointments", "Default.cshtml"), StringComparison.Ordinal));
            Assert.DoesNotContain(files, file => File.ReadAllText(file).Contains(OldAction, StringComparison.OrdinalIgnoreCase));
        }
    }
}
