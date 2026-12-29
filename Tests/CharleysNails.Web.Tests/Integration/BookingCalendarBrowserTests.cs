namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.Playwright;
    using Xunit;

    using static Microsoft.Playwright.Assertions;

    /// <summary>
    /// Uses the booking calendar in a real browser, because its behaviour is all in the page's script.
    /// Needs Google Chrome, which the build machines have, and Cloudflare's CDN, which serves the
    /// service list's script. Requests to the site itself are answered by the in-memory test app.
    /// The Azure pipeline skips the Browser category, so a browser problem cannot block a deploy.
    /// </summary>
    [Trait("Category", "Browser")]
    public class BookingCalendarBrowserTests
    {
        private const string Email = "calendar-test@example.com";
        private const string Site = "http://localhost";
        private const string ScriptHost = "cdnjs.cloudflare.com";

        // Saturday 15 December 2040, so the first clicks also change the year.
        private static readonly DateTime Now = new(2040, 12, 15, 9, 0, 0);

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(390, 844)]
        public async Task ADayFromTheNextOrPreviousMonthShouldBeSelected(int width, int height)
        {
            using var root = new TestWebApplicationFactory("Development");
            using var factory = root.WithServices(clock: new FakeClock(new DateTimeOffset(Now, TimeSpan.Zero)));
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            using var client = await factory.SignInAsync(Email);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "chrome" });
            var page = await browser.NewPageAsync(new()
            {
                ViewportSize = new() { Width = width, Height = height },
                TimezoneId = "America/Vancouver",
            });
            page.SetDefaultTimeout(15_000);
            await page.Clock.InstallAsync(new() { TimeDate = new DateTime(2040, 12, 15, 17, 0, 0, DateTimeKind.Utc) });
            await page.RouteAsync("**/*", route => AnswerAsync(route, client));

            await page.GotoAsync(Site + "/Services");
            await page.Locator(".bookNowBtn").First.ClickAsync();

            await PickDayAsync(page, "January 1, 2041", "nextMonthDay");
            await ExpectSelectedAsync(page, "January 1, 2041", "Tuesday, 1 January 2041", "01-01-2041");

            await PickDayAsync(page, "December 31, 2040", "prevMonthDay");
            await ExpectSelectedAsync(page, "December 31, 2040", "Monday, 31 December 2040", "31-12-2040");

            // The arrows only change the month, so they still clear the chosen day.
            await page.Locator(".flatpickr-next-month").ClickAsync();
            await Expect(page.Locator("#Date")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#DateText")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#time-slot-container .cell")).ToHaveCountAsync(0);

            // The same within one year.
            await PickDayAsync(page, "February 1, 2041", "nextMonthDay");
            await ExpectSelectedAsync(page, "February 1, 2041", "Friday, 1 February 2041", "01-02-2041");

            await PickDayAsync(page, "January 31, 2041", "prevMonthDay");
            await ExpectSelectedAsync(page, "January 31, 2041", "Thursday, 31 January 2041", "31-01-2041");
        }

        private static async Task PickDayAsync(IPage page, string label, string rowClass)
            => await page.Locator($".flatpickr-day.{rowClass}:not(.flatpickr-disabled)[aria-label='{label}']").ClickAsync();

        private static async Task ExpectSelectedAsync(IPage page, string label, string text, string submitted)
        {
            // Choosing a time also proves that the day's times were loaded.
            await page.Locator("#time-slot-container .cell").First.ClickAsync();
            await Expect(page.Locator("#Time")).Not.ToHaveValueAsync(string.Empty);

            // The calendar is redrawn when the new month's free days arrive. The day must stay selected.
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(page.Locator("#DateText")).ToHaveValueAsync(text);
            await Expect(page.Locator("#Date")).ToHaveValueAsync(submitted);
            await Expect(page.Locator(".flatpickr-day.selected")).ToHaveAttributeAsync("aria-label", label);
            await Expect(page.Locator(".flatpickr-day.selected")).Not.ToHaveClassAsync(new Regex("MonthDay"));
        }

        private static async Task AnswerAsync(IRoute route, HttpClient client)
        {
            var url = new Uri(route.Request.Url);
            if (url.Host == ScriptHost)
            {
                await route.ContinueAsync();
                return;
            }

            if (url.Host != "localhost")
            {
                await route.AbortAsync();
                return;
            }

            using var response = await client.GetAsync(url.PathAndQuery);
            await route.FulfillAsync(new()
            {
                Status = (int)response.StatusCode,
                ContentType = response.Content.Headers.ContentType?.ToString(),
                BodyBytes = await response.Content.ReadAsByteArrayAsync(),
            });
        }
    }
}
