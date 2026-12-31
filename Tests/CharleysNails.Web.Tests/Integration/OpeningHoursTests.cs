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
    using CharleysNails.Web.Tests.Fakes;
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
                "Opening Hours Monday–Friday · 10 am–7 pm Saturday · 10 am–6 pm Sunday · Closed",
                text,
                StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(2027, 1, 2, "Family Day, Monday 15 February")]
        [InlineData(2027, 2, 15, "Family Day, Monday 15 February")] // today
        [InlineData(2027, 12, 26, "New Year's Day, Saturday 1 January")]
        public async Task TheFooterShouldShowTheNextHoliday(int year, int month, int day, string expected)
        {
            using var root = new TestWebApplicationFactory("Staging");
            using var factory = root.WithServices(clock: new FakeClock(new DateTimeOffset(year, month, day, 12, 0, 0, TimeSpan.Zero)));

            var html = WebUtility.HtmlDecode(await factory.CreateClient().GetStringAsync("/Home/Privacy"));

            Assert.Contains("Closed on BC statutory holidays.", html, StringComparison.Ordinal);
            Assert.Contains($"Next closure: {expected}<", html, StringComparison.Ordinal);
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
