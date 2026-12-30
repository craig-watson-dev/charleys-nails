namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Concurrent;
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
    /// Needs Google Chrome, which the build machines have. The in-memory test app answers every
    /// request, and anything from another site is blocked, so the tests do not need the internet.
    /// The Azure pipeline skips the Browser category, so a browser problem cannot block a deploy.
    /// </summary>
    [Trait("Category", "Browser")]
    public class BookingCalendarBrowserTests
    {
        private const string Email = "calendar-test@example.com";
        private const string Site = "http://localhost";

        // Saturday 15 December 2040, so the first clicks also change the year.
        private static readonly DateTime Now = new(2040, 12, 15, 9, 0, 0);

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(390, 844)]
        public async Task ADayFromTheNextOrPreviousMonthShouldBeSelected(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;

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

        // With the extra 30 minutes the last start on a weekday moves from 6:30 PM to 6:00 PM.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(390, 844)]
        public async Task NailArtShouldKeepTheDateAndOnlyClearATimeNoLongerOffered(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var nailArt = page.Locator("#HasNailArt");
            var times = page.Locator("#time-slot-container .cell");

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.GetByText("6:00 PM", new() { Exact = true }).ClickAsync();

            await nailArt.CheckAsync();
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.Locator("#Time")).ToHaveValueAsync("6:00 PM");
            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("6:00 PM");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");

            await nailArt.UncheckAsync();
            await Expect(times.Last).ToHaveTextAsync("6:30 PM");
            await Expect(page.Locator("#Time")).ToHaveValueAsync("6:00 PM");
            await times.Last.ClickAsync();

            await nailArt.CheckAsync();
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.Locator("#Time")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveCountAsync(0);
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
        }

        [Fact]
        public async Task NailArtShouldKeepADateThatHasNoTimesLeft()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await page.RouteAsync("**/Services/Available*hasNailArt=true*", route => route.FulfillAsync(new()
            {
                ContentType = "application/json",
                Body = "[]",
            }));

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.Locator("#time-slot-container .cell").First.ClickAsync();
            await page.Locator("#HasNailArt").CheckAsync();

            await Expect(page.Locator("#time-slot-container")).ToContainTextAsync("No times available.");
            await Expect(page.Locator("#Time")).ToHaveValueAsync(string.Empty);
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task WithoutAServiceTheCalendarShouldShowTheShortestServicesDays(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var hint = page.GetByText("Pick a service to see times.");
            var calendar = page.Locator(".flatpickr-calendar");
            var times = page.Locator("#time-slot-container .cell");
            await Expect(hint).ToBeHiddenAsync();
            var shortest = await page.Locator(".bookNowBtn[data-service-name='Manicure']").GetAttributeAsync("data-service-id");
            var lookups = new ConcurrentQueue<string>();
            page.Request += (_, request) =>
            {
                if (request.Url.Contains("/Services/Available"))
                {
                    lookups.Enqueue(request.Url);
                }
            };

            await page.GotoAsync(Site + "/Services?openBooking=true");
            await Expect(hint).ToBeVisibleAsync();
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            var hintBox = await hint.BoundingBoxAsync();
            var calendarBox = await calendar.BoundingBoxAsync();
            Assert.True(hintBox!.Y + hintBox.Height <= calendarBox!.Y + 1);
            Assert.Equal(calendarBox.X, hintBox.X, 1.0);
            var panelBox = await page.Locator("#bookingFormPanel").BoundingBoxAsync();
            Assert.True(hintBox.Y - panelBox!.Y >= 12, "The hint is too close to the banner.");
            var top = await TopAsync(calendar);

            // Sundays stay grey. A free day can be chosen, but has no times to show yet.
            await Expect(page.Locator("[aria-label='December 16, 2040']")).ToHaveClassAsync(new Regex("flatpickr-disabled"));
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            await Expect(times).ToHaveCountAsync(0);
            Assert.NotEmpty(lookups);
            Assert.All(lookups, url => Assert.Contains($"/AvailableDays?serviceId={shortest}&", url));

            // An hour-long service must start by 6:00 PM.
            await ChooseServiceAsync(page, "Pedicure");
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(hint).ToBeHiddenAsync();
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            Assert.Contains(lookups, url => url.Contains("/AvailableDays?") && !url.Contains($"serviceId={shortest}&"));
            Assert.Equal(top, await TopAsync(calendar));
        }

        // On a weekday the last start is 6:30 PM for a manicure and 6:00 PM for a pedicure.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(390, 844)]
        public async Task SwitchingServiceShouldKeepTheDateAndOnlyClearATimeNoLongerOffered(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var times = page.Locator("#time-slot-container .cell");
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.GetByText("6:00 PM", new() { Exact = true }).ClickAsync();

            await ChooseServiceAsync(page, "Pedicure");
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.Locator("#Time")).ToHaveValueAsync("6:00 PM");
            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("6:00 PM");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");

            await ChooseServiceAsync(page, "Manicure");
            await Expect(times.Last).ToHaveTextAsync("6:30 PM");
            await times.Last.ClickAsync();
            await ChooseServiceAsync(page, "Pedicure");
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.Locator("#Time")).ToHaveValueAsync(string.Empty);
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");

            // Nail art stays ticked, and still counts.
            await page.Locator("#HasNailArt").CheckAsync();
            await Expect(times.Last).ToHaveTextAsync("5:30 PM");
            await ChooseServiceAsync(page, "Manicure");
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.Locator("#HasNailArt")).ToBeCheckedAsync();
        }

        [Fact]
        public async Task SwitchingServiceShouldClearADateThatIsNotFreeForIt()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            var id = await page.Locator(".bookNowBtn[data-service-name='Pedicure']").GetAttributeAsync("data-service-id");
            await page.RouteAsync($"**/Services/Available*serviceId={id}&*", route => route.FulfillAsync(new()
            {
                ContentType = "application/json",
                Body = "[]",
            }));
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.Locator("#time-slot-container .cell").First.ClickAsync();

            await ChooseServiceAsync(page, "Pedicure");

            await Expect(page.Locator("#DateText")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#Date")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#Time")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#time-slot-container .cell")).ToHaveCountAsync(0);
            await Expect(page.Locator(".flatpickr-day.selected")).ToHaveCountAsync(0);
            await Expect(page.Locator("[aria-label='January 2, 2041']")).ToHaveClassAsync(new Regex("flatpickr-disabled"));
        }

        [Fact]
        public async Task CancellingShouldForgetTheChosenDay()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.Locator("#closeBookingForm").ClickAsync();
            await Expect(page.Locator("#bookingFormPanel")).ToBeHiddenAsync();

            await page.Locator(".bookNowBtn[data-service-name='Pedicure']").ClickAsync();

            await Expect(page.Locator("#bookingFormPanel")).ToBeVisibleAsync();
            await Expect(page.Locator("#Date")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator(".flatpickr-day.selected")).ToHaveCountAsync(0);
            await Expect(page.Locator(".flatpickr-monthDropdown-months")).ToHaveValueAsync("11");
        }

        // A free weekday has 18 times, which make a list taller than the calendar.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task ALongTimeListShouldNotMoveTheCalendar(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var calendar = page.Locator(".flatpickr-calendar");
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            var before = await TopAsync(calendar);
            var buttonsBefore = await TopAsync(page.Locator(".bookingActions"));

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await Expect(page.Locator("#time-slot-container .cell")).ToHaveCountAsync(18);

            Assert.Equal(before, await TopAsync(calendar));
            if (width >= 1100)
            {
                var list = await page.Locator("#time-slot-container").BoundingBoxAsync();
                Assert.True(list!.Height > (await calendar.BoundingBoxAsync())!.Height);
                Assert.Equal(buttonsBefore, await TopAsync(page.Locator(".bookingActions")));
            }

            await Expect(calendar).ToHaveCSSAsync("border-top-color", "rgb(51, 0, 51)");
        }

        // With nail art, a manicure must start by 6:00 PM.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(390, 844)]
        public async Task AnAssistantSlotShouldOpenTheFormFilledIn(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var id = await page.Locator(".bookNowBtn[data-service-name='Manicure']").GetAttributeAsync("data-service-id");
            var answer = $$"""
                {"failed":false,"reply":"Try <b id='injected'>this</b>.","slots":[
                {"label":"<i>2:30 PM</i>","url":"/Services?openBooking=true&serviceId={{id}}&date=2041-01-02&time=14:30&nailArt=true"}]}
                """;
            await AnswerAssistantAsync(page, answer);

            await page.GotoAsync(Site + "/Services");
            await AskAssistantAsync(page);
            await Expect(page.Locator("#bookingAssistantReply")).ToHaveTextAsync("Try <b id='injected'>this</b>.");
            await Expect(page.Locator("#bookingAssistantError")).ToBeHiddenAsync();
            await page.GetByText("<i>2:30 PM</i>").ClickAsync();

            await Expect(page.Locator("#bookingFormPanel")).ToBeVisibleAsync();
            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("2:30 PM");
            await Expect(page.Locator("#time-slot-container .cell").Last).ToHaveTextAsync("6:00 PM");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            await Expect(page.Locator("#Time")).ToHaveValueAsync("2:30 PM");
            await Expect(page.Locator("#HasNailArt")).ToBeCheckedAsync();
            await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync(id!);
        }

        [Theory]
        [InlineData(200, """{"failed":true}""")]
        [InlineData(500, "")]
        public async Task WhenTheAssistantFailsThePageShouldLinkToTheBookingForm(int status, string body)
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await AnswerAssistantAsync(page, body, status);

            await page.GotoAsync(Site + "/Services");
            await AskAssistantAsync(page);
            await Expect(page.Locator("#bookingAssistantError")).ToContainTextAsync("The assistant isn't available right now.");
            await Expect(page.Locator("#bookingAssistantReply")).ToBeHiddenAsync();
            await Expect(page.Locator("#serviceTileGrid")).ToBeVisibleAsync();
            await Expect(page.Locator("#bookingAssistantForm button")).ToBeEnabledAsync();

            await page.Locator("#bookingAssistantError a").ClickAsync();
            await Expect(page.Locator("#bookingFormPanel")).ToBeVisibleAsync();
        }

        [Fact]
        public async Task WhenTheAssistantLimitIsReachedThePageShouldAskTheVisitorToWait()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await AnswerAssistantAsync(page, string.Empty, 429);

            await page.GotoAsync(Site + "/Services");
            await AskAssistantAsync(page);

            await Expect(page.Locator("#bookingAssistantReply"))
                .ToHaveTextAsync("You've asked a lot of questions. Please wait a minute and try again.");
            await Expect(page.Locator("#bookingAssistantError")).ToBeHiddenAsync();
            await Expect(page.Locator("#bookingAssistantForm button")).ToBeEnabledAsync();
        }

        private static Task AnswerAssistantAsync(IPage page, string body, int status = 200)
            => page.RouteAsync("**/BookingAssistant/Ask", route => route.FulfillAsync(new()
            {
                Status = status,
                ContentType = "application/json",
                Body = body,
            }));

        private static async Task AskAssistantAsync(IPage page)
        {
            await page.Locator("#bookingAssistantForm input[name='message']").FillAsync("manicure");
            await page.Locator("#bookingAssistantForm button").ClickAsync();
        }

        private static async Task<Session> OpenBookingFormAsync(int width, int height)
        {
            var session = new Session();
            try
            {
                await session.OpenAsync(width, height);
                return session;
            }
            catch
            {
                await session.DisposeAsync();
                throw;
            }
        }

        // From the top of the page, because a click can scroll it.
        private static Task<double> TopAsync(ILocator locator)
            => locator.EvaluateAsync<double>("e => Math.round(e.getBoundingClientRect().top + window.scrollY)");

        private static async Task ChooseServiceAsync(IPage page, string name)
        {
            await page.Locator(".ts-control").ClickAsync();
            await page.Locator(".ts-dropdown .option", new() { HasTextRegex = new Regex($"^{name}$") }).ClickAsync();
        }

        private static async Task PickDayAsync(IPage page, string label, string rowClass)
            => await page.Locator($".flatpickr-day.{rowClass}:not(.flatpickr-disabled)[aria-label='{label}']").ClickAsync();

        private static async Task ExpectSelectedAsync(IPage page, string label, string text, string submitted)
        {
            // Choosing a time also proves that the day's times were loaded.
            await page.Locator("#time-slot-container .cell").First.ClickAsync();
            await Expect(page.Locator("#Time")).Not.ToHaveValueAsync(string.Empty);

            await ExpectDateAsync(page, label, text, submitted);
        }

        private static async Task ExpectDateAsync(IPage page, string label, string text, string submitted)
        {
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

        /// <summary>
        /// A signed-in customer with the booking form open for the 30-minute service.
        /// </summary>
        private sealed class Session : IAsyncDisposable
        {
            private readonly TestWebApplicationFactory root = new("Development");
            private IDisposable? factory;
            private HttpClient? client;
            private IPlaywright? playwright;
            private IBrowser? browser;

            public IPage Page { get; private set; } = null!;

            public async Task OpenAsync(int width, int height)
            {
                var app = this.root.WithServices(clock: new FakeClock(new DateTimeOffset(Now, TimeSpan.Zero)));
                this.factory = app;
                await app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
                this.client = await app.SignInAsync(Email);

                this.playwright = await Playwright.CreateAsync();
                this.browser = await this.playwright.Chromium.LaunchAsync(new() { Channel = "chrome" });
                this.Page = await this.browser.NewPageAsync(new()
                {
                    ViewportSize = new() { Width = width, Height = height },
                    TimezoneId = "America/Vancouver",
                });
                this.Page.SetDefaultTimeout(15_000);
                await this.Page.Clock.InstallAsync(new() { TimeDate = new DateTime(2040, 12, 15, 17, 0, 0, DateTimeKind.Utc) });
                await this.Page.RouteAsync("**/*", route => AnswerAsync(route, this.client));

                await this.Page.GotoAsync(Site + "/Services");
                await this.Page.Locator(".bookNowBtn[data-service-name='Manicure']").ClickAsync();
                await this.Page.Locator(".flatpickr-calendar").WaitForAsync();
            }

            public async ValueTask DisposeAsync()
            {
                if (this.browser != null)
                {
                    await this.browser.DisposeAsync();
                }

                this.playwright?.Dispose();
                this.client?.Dispose();
                this.factory?.Dispose();
                this.root.Dispose();
            }
        }
    }
}
