// Tests/CharleysNails.Web.Tests/Integration/OpeningHoursTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http.Json;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class OpeningHoursTests
    {
        [Fact]
        public async Task TheFooterShouldShowTheContactDetailsAndOpeningHours()
        {
            using var factory = new TestWebApplicationFactory("Staging");

            var html = await factory.CreateClient().GetStringAsync("/Home/Privacy");
            var text = Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " ")), "\\s+", " ");

            Assert.Contains(
                "Contact North Vancouver, BC hello@example.com 604-555-0100 " +
                "Opening Hours Monday–Friday · 10 am–7 pm Saturday · 10 am–6 pm Sunday · Closed Closed on BC statutory holidays. Copyright",
                text,
                StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheCalendarShouldGetTheHolidaysOfAYear()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();

            var holidays = await client.GetFromJsonAsync<Dictionary<string, string>>("/Services/Holidays?year=2027");

            Assert.Equal(11, holidays!.Count);
            Assert.Equal("Canada Day", holidays["2027-07-01"]);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/Services/Holidays?year=0")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/Services/Holidays?year=10000")).StatusCode);
        }

        // The summary shows the date in words, which the server does not accept.
        [Fact]
        public async Task TheBookingFormShouldSubmitTheHiddenDateAndNotTheDateInWords()
        {
            using var factory = new TestWebApplicationFactory("Staging");

            var html = await factory.CreateClient().GetStringAsync("/Services");

            Assert.Contains("type=\"hidden\" id=\"Date\" name=\"Date\"", html, StringComparison.Ordinal);
            Assert.Contains("type=\"hidden\" id=\"Time\" name=\"Time\"", html, StringComparison.Ordinal);
            Assert.Contains("<div id=\"bookingSummary\"", html, StringComparison.Ordinal);
        }

        // The calendar only lets customers pick the days in this list.
        [Fact]
        public async Task TheCalendarShouldOfferEveryDayExceptSundays()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();
            int serviceId;
            using (var scope = factory.Services.CreateScope())
            {
                serviceId = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                    .Services.Select(x => x.Id).FirstAsync();
            }

            var days = await client.GetFromJsonAsync<DateOnly[]>(
                $"/Services/AvailableDays?serviceId={serviceId}&hasNailArt=false&year=2040&month=1");

            var expected = Enumerable.Range(1, 31)
                .Select(x => new DateOnly(2040, 1, x))
                .Where(x => x.DayOfWeek != DayOfWeek.Sunday);
            Assert.Equal(expected, days);
        }
    }
}
