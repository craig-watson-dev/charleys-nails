namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Concurrent;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;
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
            var step = page.GetByText("2. Pick a day");
            var calendar = page.Locator(".flatpickr-calendar");
            var times = page.Locator("#time-slot-container .cell");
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
            await Expect(step).ToBeVisibleAsync();
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            var stepBox = await step.BoundingBoxAsync();
            var calendarBox = await calendar.BoundingBoxAsync();
            Assert.True(stepBox!.Y + stepBox.Height <= calendarBox!.Y + 1);
            Assert.Equal(calendarBox.X, stepBox.X, 1.0);
            var panelBox = await page.Locator("#bookingFormPanel").BoundingBoxAsync();
            Assert.True(stepBox.Y - panelBox!.Y >= 12, "The label is too close to the banner.");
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

        // Three columns for more than 14 times, otherwise two.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(1150, 900)]
        [InlineData(700, 900)]
        [InlineData(390, 844)]
        public async Task TheNumberOfTimesShouldSetTheColumnsAndNotMoveTheCalendar(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var calendar = page.Locator(".flatpickr-calendar");
            var times = page.Locator("#time-slot-container .cell");
            await AnswerTimesAsync(page, "2041-01-03", 14);
            await AnswerTimesAsync(page, "2041-01-04", 15);
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            var before = await PositionAsync(calendar);
            string? buttonsBefore = null;

            // A free weekday has 18 times.
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await ExpectTimesAsync(18, 3);
            await page.Locator("[aria-label='January 3, 2041']").ClickAsync();
            await ExpectTimesAsync(14, 2);
            await page.Locator("[aria-label='January 4, 2041']").ClickAsync();
            await ExpectTimesAsync(15, 3);

            await Expect(calendar).ToHaveCSSAsync("border-top-color", "rgb(51, 0, 51)");

            async Task ExpectTimesAsync(int count, int columns)
            {
                await Expect(times).ToHaveCountAsync(count);
                await WaitForSlideAsync(page);
                var shown = await page.EvaluateAsync<int>(
                    "() => new Set([...document.querySelectorAll('.slotGrid .cell')].map(e => e.offsetLeft)).size");
                Assert.Equal(columns, shown);
                Assert.Equal(before, await PositionAsync(calendar));
                if (width >= 1100)
                {
                    // Only the first times move the form.
                    buttonsBefore ??= await PositionAsync(page.Locator(".bookingActions"));
                    Assert.Equal(buttonsBefore, await PositionAsync(page.Locator(".bookingActions")));
                }

                // The times fit in their boxes, and nothing is wider than the screen.
                Assert.True(await page.EvaluateAsync<bool>(
                    "() => [document.documentElement, ...document.querySelectorAll('.slotGrid .cell')].every(e => e.scrollWidth <= e.clientWidth)"));
            }
        }

        // The assistant's heading, the service box and the calendar's month bar.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task TheThreeDarkBarsShouldMatch(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            await ExpectMatchingBarsAsync();

            // Without a service the box shows its placeholder, which is a different element.
            await page.GotoAsync(Site + "/Services?openBooking=true");
            await page.Locator(".flatpickr-calendar").WaitForAsync();
            await ExpectMatchingBarsAsync();

            async Task ExpectMatchingBarsAsync()
            {
                // A bar is from its top border to its bottom edge. Each text must be in the middle of it.
                var bars = await page.EvaluateAsync<string[]>("""
                    () => {
                        const box = s => document.querySelector(s).getBoundingClientRect();
                        const bar = (outer, inner, texts) => {
                            const top = box(outer).top, bottom = box(inner).bottom;
                            const fonts = texts.map(s => {
                                const text = document.querySelector(s), style = getComputedStyle(text), range = document.createRange();
                                range.selectNodeContents(text);
                                // The month and year boxes have no text to measure, so their own boxes are used.
                                const at = text.matches('h2, .item') ? range.getBoundingClientRect() : text.getBoundingClientRect();
                                const offset = Math.abs((at.top + at.bottom) / 2 - (top + bottom) / 2);
                                return `${style.fontSize} ${style.fontWeight} ${offset <= 0.5 ? 'centred' : 'off by ' + offset + ' in ' + s}`;
                            });
                            return `${Math.round((bottom - top) * 10) / 10}px: ${[...new Set(fonts)].join(', ')}`;
                        };
                        const service = document.querySelector('.ts-control .item') ? '.ts-control .item' : '.ts-control input';
                        return [
                            bar('.bookingAssistant', '.bookingAssistantHeading', ['.bookingAssistantHeading']),
                            bar('.ts-control', '.ts-control', [service]),
                            bar('.flatpickr-calendar', '.flatpickr-month', ['.flatpickr-monthDropdown-months', '.cur-year']),
                        ];
                    }
                    """);
                Assert.All(bars, bar => Assert.Equal("36px: 18.9px 300 centred", bar));

                if (width >= 1255)
                {
                    // Read together, because the page can still be moving.
                    var tops = await page.EvaluateAsync<double[]>(
                        "() => ['.bookingAssistant', '.ts-control', '.flatpickr-calendar', '#DateText'].map(s => document.querySelector(s).getBoundingClientRect().top)");
                    Assert.Equal(tops[0], tops[1], 0.1);
                    Assert.Equal(tops[2], tops[3], 0.1);
                }
            }
        }

        // With nail art, a manicure must start by 6:00 PM.
        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task AnAssistantSlotShouldFillInTheFormWithoutReloading(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var id = await page.Locator(".bookNowBtn[data-service-name='Manicure']").GetAttributeAsync("data-service-id");
            var answer = $$$"""
                {"failed":false,"reply":"Try <b id='injected'>this</b>.","slots":[
                {"label":"<i>2:30 PM</i>","url":"/not-used","booking":{"serviceId":{{{id}}},"date":"02-01-2041","time":"2:30 PM","hasNailArt":true}},
                {"label":"11:00 AM","url":"/not-used","booking":{"serviceId":{{{id}}},"date":"20-12-2040","time":"11:00 AM","hasNailArt":false}}]}
                """;
            await AnswerAssistantAsync(page, answer);
            await page.EvaluateAsync("() => { window.isSamePage = true; }");

            // Other choices, which the slot must replace.
            await ChooseServiceAsync(page, "Pedicure");
            await PickDayAsync(page, "January 1, 2041", "nextMonthDay");
            await page.Locator("#time-slot-container .cell").First.ClickAsync();

            await AskAssistantAsync(page);
            await Expect(page.Locator("#bookingAssistantReply")).ToHaveTextAsync("Try <b id='injected'>this</b>.");
            await Expect(page.Locator("#bookingAssistantError")).ToBeHiddenAsync();
            await page.GetByText("<i>2:30 PM</i>").ClickAsync();

            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("2:30 PM");
            await Expect(page.Locator("#time-slot-container .cell").Last).ToHaveTextAsync("6:00 PM");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            await Expect(page.Locator("#Time")).ToHaveValueAsync("2:30 PM");
            await Expect(page.Locator("#HasNailArt")).ToBeCheckedAsync();
            await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync(id!);

            // The date, the time and the buttons are in sight, and the sticky menu does not cover the date.
            var isFormInSight = """
                () => ['#DateText', '.bookingActions .btn'].every(s => {
                    const part = document.querySelector(s);
                    const box = part.getBoundingClientRect();
                    return part.contains(document.elementFromPoint(box.x + 20, box.y + 2));
                })
                """;
            await page.WaitForFunctionAsync(isFormInSight);

            // The buttons stay, so another one can be chosen. This one goes back a month and a year.
            await page.GetByText("11:00 AM", new() { Exact = true }).First.ClickAsync();
            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("11:00 AM");
            await ExpectDateAsync(page, "December 20, 2040", "Thursday, 20 December 2040", "20-12-2040");
            await Expect(page.Locator("#HasNailArt")).Not.ToBeCheckedAsync();

            Assert.True(await page.EvaluateAsync<bool>("() => window.isSamePage === true"));
        }

        [Theory]
        [InlineData("Pedicure", true)]
        [InlineData(null, false)]
        public async Task AServiceInTheAddressShouldBeChosen(string? name, bool isChosen)
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            var id = name == null
                ? "999999"
                : await page.Locator($".bookNowBtn[data-service-name='{name}']").GetAttributeAsync("data-service-id");

            await page.GotoAsync($"{Site}/Services?openBooking=true&serviceId={id}");

            await Expect(page.Locator("#bookingFormPanel")).ToBeVisibleAsync();
            await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync(isChosen ? id! : string.Empty);
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            if (isChosen)
            {
                await Expect(page.Locator("#time-slot-container .cell").Last).ToHaveTextAsync("6:00 PM");
            }
        }

        [Fact]
        public async Task ATimeInTheAddressShouldBeFilledIn()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            var id = await page.Locator(".bookNowBtn[data-service-name='Manicure']").GetAttributeAsync("data-service-id");

            await page.GotoAsync($"{Site}/Services?openBooking=true&serviceId={id}&date=2041-01-02&time=14:30&nailArt=true");

            await Expect(page.Locator("#time-slot-container .cell.select")).ToHaveTextAsync("2:30 PM");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            await Expect(page.Locator("#HasNailArt")).ToBeCheckedAsync();
            await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync(id!);
        }

        [Theory]
        [InlineData(1920, 1080, true)]
        [InlineData(1255, 900, true)]
        [InlineData(1150, 900, false)]
        [InlineData(390, 844, false)]
        public async Task TheAssistantShouldOnlyShowWithTheFormAndBesideItIfThereIsRoom(int width, int height, bool isBeside)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var assistant = page.Locator(".bookingAssistant");
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");

            var box = await assistant.BoundingBoxAsync();
            var calendar = await page.Locator(".flatpickr-calendar").BoundingBoxAsync();
            var service = await page.Locator(".ts-control").BoundingBoxAsync();
            if (isBeside)
            {
                Assert.InRange(box!.Width, 320, 360);
                Assert.True(box.X + box.Width < calendar!.X);
                Assert.Equal(service!.Y, box.Y, 1.0);
            }
            else
            {
                Assert.True(box!.Y + box.Height < service!.Y);
            }

            // Nothing is wider than the screen, and the buttons' text fits.
            Assert.True(await page.EvaluateAsync<bool>(
                "() => [document.documentElement, ...document.querySelectorAll('.bookingActions .btn')].every(e => e.scrollWidth <= e.clientWidth + 1)"));

            await page.Locator("#closeBookingForm").ClickAsync();
            await Expect(assistant).ToBeHiddenAsync();
            await page.GotoAsync(Site + "/Services");
            await Expect(assistant).ToBeHiddenAsync();
            await page.GotoAsync(Site + "/Services?openBooking=true");
            await Expect(assistant).ToBeVisibleAsync();
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task TheMonthArrowsShouldBeWhiteAndLightPurpleOnHover(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var previous = page.Locator(".flatpickr-prev-month");

            // There is no earlier month to go back to at first.
            await Expect(previous).ToBeHiddenAsync();
            await page.Locator(".flatpickr-next-month").ClickAsync();
            await Expect(previous).ToBeVisibleAsync();

            foreach (var name in new[] { ".flatpickr-prev-month", ".flatpickr-next-month" })
            {
                var arrow = page.Locator(name);
                var shape = arrow.Locator("svg path").First;
                await page.Locator(".flatpickr-weekdays").HoverAsync();
                await Expect(shape).ToHaveCSSAsync("fill", "rgb(255, 255, 255)");
                await arrow.HoverAsync();
                await Expect(shape).ToHaveCSSAsync("fill", "rgb(220, 170, 233)");

                // Level with the month's name.
                var offset = await page.EvaluateAsync<double>(
                    """
                    name => {
                        const middle = s => { const box = document.querySelector(s).getBoundingClientRect(); return (box.top + box.bottom) / 2; };
                        return middle(name + ' svg') - middle('.flatpickr-monthDropdown-months');
                    }
                    """,
                    name);
                Assert.InRange(offset, -0.5, 0.5);
            }
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task ADayWithoutAServiceShouldAskForTheServiceNext(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var prompt = page.Locator("#bookingServicePrompt");
            var error = page.Locator("#bookingServiceError");
            var service = page.Locator(".ts-control");
            var times = page.Locator("#time-slot-container .cell");
            await page.GotoAsync(Site + "/Services?openBooking=true");
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            await Expect(prompt).ToBeEmptyAsync();
            var dateBox = await PositionAsync(page.Locator("#DateText"));

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");

            await Expect(prompt).ToHaveTextAsync("Now choose a service to see times for Wednesday, 2 January.");
            await Expect(service.Locator("input")).ToBeFocusedAsync();
            await Expect(page.Locator(".ts-dropdown")).ToBeHiddenAsync();
            await Expect(times).ToHaveCountAsync(0);
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            Assert.True(await page.EvaluateAsync<bool>(
                "() => document.documentElement.scrollWidth <= innerWidth && document.querySelector('#bookingServicePrompt').getBoundingClientRect().right <= innerWidth"));
            Assert.Equal(dateBox, await PositionAsync(page.Locator("#DateText")));

            // Submitting too early shows the error in the same place.
            await page.Locator(".bookingActions button[type='submit']").ClickAsync();
            await Expect(error).ToHaveTextAsync("Please select a service.");
            await Expect(service).ToBeInViewportAsync();
            await Expect(prompt).ToBeHiddenAsync();
            await Expect(service).ToHaveCSSAsync("outline-style", "none");

            await ChooseServiceAsync(page, "Pedicure");

            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await times.Last.ClickAsync();
            await Expect(prompt).ToBeEmptyAsync();
            await Expect(service).ToHaveCSSAsync("outline-style", "none");
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task ATimeThatWasJustBookedShouldAskForAnother(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var message = page.Locator("#bookingTimeTaken");
            var times = page.Locator("#time-slot-container .cell");
            var id = await page.Locator(".bookNowBtn[data-service-name='Manicure']").GetAttributeAsync("data-service-id");
            await session.BookAsync(int.Parse(id!), new DateTimeOffset(2041, 1, 2, 14, 30, 0, TimeSpan.Zero));

            await page.GotoAsync($"{Site}/Services?openBooking=true&serviceId={id}&date=2041-01-02&time=14:30&nailArt=true");

            await Expect(message).ToHaveTextAsync("Sorry, that time was just booked. Please pick another.");
            await Expect(message).ToBeInViewportAsync(new() { Ratio = 1 });
            await Expect(message).ToHaveCSSAsync("color", "rgb(220, 53, 69)");
            await Expect(times.Last).ToHaveTextAsync("6:00 PM");
            await Expect(page.GetByText("2:30 PM", new() { Exact = true })).ToHaveCountAsync(0);
            await WaitForSlideAsync(page);
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
            await Expect(page.Locator("#Time")).ToHaveValueAsync(string.Empty);
            await Expect(page.Locator("#HasNailArt")).ToBeCheckedAsync();
            await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync(id!);

            var label = await page.GetByText("3. Pick a time").BoundingBoxAsync();
            var box = await message.BoundingBoxAsync();
            var first = await times.First.BoundingBoxAsync();
            Assert.True(label!.Y + label.Height <= box!.Y + 0.5);
            Assert.True(box.Y + box.Height <= first!.Y);
            Assert.True(box.X + box.Width <= width);

            await times.First.ClickAsync();
            await Expect(message).ToBeHiddenAsync();
            await Expect(page.Locator("#Time")).ToHaveValueAsync("10:00 AM");
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task EachPartShouldHaveItsStepAboveIt(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");
            var time = page.GetByText("3. Pick a time");
            await Expect(time).ToBeHiddenAsync();

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.Locator("#time-slot-container .cell").First.ClickAsync();
            await WaitForSlideAsync(page);

            await ExpectAboveAsync("1. Choose a service", ".ts-control");
            await ExpectAboveAsync("2. Pick a day", ".flatpickr-calendar");
            await ExpectAboveAsync("3. Pick a time", "#time-slot-picker");

            // The steps are in order: the service above the calendar, and the times beside it or below it.
            var service = await page.Locator(".ts-control").BoundingBoxAsync();
            var calendar = await page.Locator(".flatpickr-calendar").BoundingBoxAsync();
            var times = await page.Locator("#time-slot-picker").BoundingBoxAsync();
            Assert.Equal(service!.X, calendar!.X, 1.0);
            Assert.True(width < 1100 || Math.Abs(service.Width - calendar.Width) < 1);
            Assert.True(service.Y + service.Height < calendar.Y);
            Assert.True(width >= 620 ? calendar.X + calendar.Width < times!.X : calendar.Y + calendar.Height < times!.Y);
            await Expect(page.GetByText("Pick a service to see times.")).ToHaveCountAsync(0);

            async Task ExpectAboveAsync(string text, string part)
            {
                await Expect(page.GetByText(text)).ToBeVisibleAsync();
                var label = await page.GetByText(text).BoundingBoxAsync();
                var box = await page.Locator(part).BoundingBoxAsync();
                Assert.Equal(box!.X, label!.X, 1.0);
                Assert.InRange(box.Y - (label.Y + label.Height), -0.5, 6);
            }
        }

        [Theory]
        [InlineData(1920, 1080, false)]
        [InlineData(1255, 900, false)]
        [InlineData(390, 844, false)]
        [InlineData(1920, 1080, true)]
        public async Task TheServiceBoxShouldPulseUntilAServiceIsChosen(int width, int height, bool isMotionReduced)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var service = page.Locator(".ts-control");
            await page.EmulateMediaAsync(new() { ReducedMotion = isMotionReduced ? ReducedMotion.Reduce : ReducedMotion.NoPreference });
            await Expect(service).ToHaveCSSAsync("animation-name", "none");
            await Expect(service).ToHaveCSSAsync("outline-style", "none");

            await page.GotoAsync(Site + "/Services?openBooking=true");

            await Expect(service).ToHaveCSSAsync("animation-name", isMotionReduced ? "none" : "bookingServicePulse");
            await Expect(service).ToHaveCSSAsync("outline-style", "solid");
            var placeholder = await page.EvaluateAsync<string>("""
                () => {
                    const item = document.querySelector('.ts-control .item');
                    const style = item ? getComputedStyle(item) : getComputedStyle(document.querySelector('.ts-control input'), '::placeholder');
                    return style.color + ' ' + style.fontStyle;
                }
                """);
            Assert.Equal("rgb(187, 187, 187) italic", placeholder);

            await ChooseServiceAsync(page, "Pedicure");
            await Expect(service).ToHaveCSSAsync("animation-name", "none");
            await Expect(service).ToHaveCSSAsync("outline-style", "none");
            await Expect(page.Locator(".ts-control .item")).ToHaveCSSAsync("font-style", "normal");
        }

        [Theory]
        [InlineData(1920, 1080)]
        [InlineData(1255, 900)]
        [InlineData(390, 844)]
        public async Task EachBookNowButtonShouldOpenTheFormWithItsService(int width, int height)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var buttons = page.Locator(".tileCard .bookNowBtn");
            var count = await page.Locator(".tileCard").CountAsync();
            Assert.True(count > 1);
            await Expect(buttons).ToHaveCountAsync(count);

            for (var i = 0; i < count; i++)
            {
                await page.GotoAsync(Site + "/Services");
                await Expect(page.Locator("#bookingFormPanel")).ToBeHiddenAsync();
                await buttons.Nth(i).ClickAsync();

                await Expect(page.Locator(".ts-control .item")).ToHaveTextAsync((await buttons.Nth(i).GetAttributeAsync("data-service-name"))!);
                await Expect(page.Locator("#bookingServiceSelect")).ToHaveValueAsync((await buttons.Nth(i).GetAttributeAsync("data-service-id"))!);

                // Also from a card far down the page.
                await Expect(page.Locator(".flatpickr-calendar")).ToBeInViewportAsync(new() { Ratio = 0.9f });
            }
        }

        // The calendar, the times and then the form: from left to right with level tops, or from top to bottom.
        [Theory]
        [InlineData(1920, 1080, true)]
        [InlineData(1255, 900, true)]
        [InlineData(1150, 900, true)]
        [InlineData(390, 844, false)]
        public async Task TheTimesShouldBeBetweenTheCalendarAndTheForm(int width, int height, bool isInOneRow)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");

            // Without times there is no gap for them.
            var gap = await page.EvaluateAsync<double>($$"""
                () => {
                    const calendar = document.querySelector('.flatpickr-calendar').getBoundingClientRect();
                    const form = document.querySelector('#DateText').getBoundingClientRect();
                    return {{(isInOneRow ? "form.left - calendar.right" : "form.top - calendar.bottom")}};
                }
                """);
            Assert.InRange(gap, 10, 30);

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await page.Locator("#time-slot-container .cell").First.ClickAsync();
            await WaitForSlideAsync(page);

            // Left, top, right and bottom of each.
            var boxes = await page.EvaluateAsync<double[][]>("""
                () => ['.flatpickr-calendar', '#time-slot-picker', '#DateText', '.bookingActions'].map(s => {
                    const box = document.querySelector(s).getBoundingClientRect();
                    return [box.left, box.top, box.right, box.bottom];
                })
                """);
            var (calendar, times, form, buttons) = (boxes[0], boxes[1], boxes[2], boxes[3]);
            if (isInOneRow)
            {
                Assert.InRange(times[0] - calendar[2], 0, 20);
                Assert.True(times[2] < form[0]);
                Assert.Equal(calendar[1], times[1], 0.1);
                Assert.Equal(calendar[1], form[1], 0.1);
                Assert.InRange(buttons[3] - calendar[3], -2, 5);
                Assert.Equal(form[0], buttons[0], 0.1);
            }
            else
            {
                Assert.InRange(times[1] - calendar[3], 20, 40);
                Assert.True(times[3] < form[1]);
            }

            Assert.True(form[3] < buttons[1]);
        }

        [Theory]
        [InlineData(1920, 1080, false)]
        [InlineData(1255, 900, false)]
        [InlineData(390, 844, false)]
        [InlineData(1920, 1080, true)]
        [InlineData(390, 844, true)]
        public async Task TheTimesShouldSlideFromBehindTheCalendarAndBack(int width, int height, bool isMotionReduced)
        {
            await using var session = await OpenBookingFormAsync(width, height);
            var page = session.Page;
            var times = page.Locator("#time-slot-container .cell");
            await page.EmulateMediaAsync(new() { ReducedMotion = isMotionReduced ? ReducedMotion.Reduce : ReducedMotion.NoPreference });
            await page.WaitForFunctionAsync("() => !$('#bookingFormPanel').is(':animated')");

            // Each slide is noted when it starts, with where the times are then. In every frame the calendar's place
            // is noted, and the space between the times and the form, which only stays the same if they move together.
            await page.EvaluateAsync("""
                () => {
                    window.slides = [];
                    window.calendarPlaces = new Set();
                    window.formPlaces = [];
                    window.spaces = [];
                    const container = document.querySelector('#time-slot-container');
                    const calendar = document.querySelector('.flatpickr-calendar');
                    container.addEventListener('transitionrun', event => {
                        if (event.target !== container || event.propertyName !== 'transform') return;
                        const slide = container.getAnimations().find(a => a.transitionProperty === 'transform');
                        const timing = slide.effect.getTiming();
                        const [from, to] = slide.effect.getKeyframes().map(frame => frame.transform === 'none' ? 'shown' : 'behind');
                        slide.pause();
                        slide.currentTime = from === 'behind' ? 0 : timing.duration - 0.01;
                        const box = container.getBoundingClientRect(), cover = calendar.getBoundingClientRect();
                        const isCovered = box.left >= cover.left - 1 && box.top >= cover.top - 3 && (box.right <= cover.right || box.bottom <= cover.bottom);
                        slide.currentTime = 0;
                        slide.play();
                        window.slides.push(`${from} to ${to}, ${timing.duration}ms ${timing.easing}, ${isCovered ? 'covered' : 'not covered'}`);
                    });
                    const form = document.querySelector('#DateText');
                    const isStacked = innerWidth < 620;
                    const note = () => {
                        const box = calendar.getBoundingClientRect();
                        const formBox = form.getBoundingClientRect(), timesBox = container.getBoundingClientRect();
                        window.formPlaces.push(isStacked ? formBox.top + scrollY : formBox.left);
                        if (getComputedStyle(container).visibility === 'visible') {
                            window.spaces.push(isStacked ? formBox.top - timesBox.bottom : formBox.left - timesBox.right);
                        }
                        window.calendarPlaces.add(`${Math.round(box.left)},${Math.round(box.top + scrollY)}`);
                        requestAnimationFrame(note);
                    };
                    note();
                }
                """);

            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");
            await times.First.ClickAsync();

            // Another day's times replace them in place.
            await page.Locator("[aria-label='January 3, 2041']").ClickAsync();
            await times.First.ClickAsync();

            // The arrow clears the date.
            await page.Locator(".flatpickr-next-month").ClickAsync();
            await Expect(page.Locator("#DateText")).ToHaveValueAsync(string.Empty);
            await Expect(times).ToHaveCountAsync(0);
            await Expect(page.Locator("#time-slot-container")).ToBeHiddenAsync();

            var slides = await page.EvaluateAsync<string[]>("() => window.slides");
            Assert.Equal(
                isMotionReduced ? [] : ["behind to shown, 300ms ease-out, covered", "shown to behind, 300ms ease-out, covered"],
                slides);
            Assert.Single(await page.EvaluateAsync<string[]>("() => [...window.calendarPlaces]"));

            var spaces = await page.EvaluateAsync<double[]>("() => window.spaces");
            Assert.NotEmpty(spaces);
            Assert.All(spaces, space => Assert.Equal(spaces[0], space, 1.0));

            // The form went away and came back to its place.
            var places = await page.EvaluateAsync<double[]>("() => window.formPlaces");
            Assert.True(places.Max() - places[0] > 150);
            Assert.True(places.Min() >= places[0] - 0.5);
            Assert.Equal(places[0], places[^1], 0.1);
            if (isMotionReduced)
            {
                Assert.Equal(2, places.Select(x => Math.Round(x)).Distinct().Count());
            }
        }

        [Theory]
        [InlineData(200, """{"failed":true}""")]
        [InlineData(500, "")]
        public async Task WhenTheAssistantFailsTheFormShouldKeepItsChoices(int status, string body)
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await AnswerAssistantAsync(page, body, status);
            await PickDayAsync(page, "January 2, 2041", "nextMonthDay");

            await AskAssistantAsync(page);

            await Expect(page.Locator("#bookingAssistantError"))
                .ToHaveTextAsync("The assistant isn't available right now. Please use the booking form.");
            await Expect(page.Locator("#bookingAssistantReply")).ToBeHiddenAsync();
            await Expect(page.Locator("#bookingAssistantForm button")).ToBeEnabledAsync();
            await ExpectDateAsync(page, "January 2, 2041", "Wednesday, 2 January 2041", "02-01-2041");
        }

        [Fact]
        public async Task WhenTheAssistantLimitIsReachedThePageShouldAskTheVisitorToWait()
        {
            await using var session = await OpenBookingFormAsync(1920, 1080);
            var page = session.Page;
            await AnswerAssistantAsync(page, string.Empty, 429);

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

        private static Task AnswerTimesAsync(IPage page, string date, int count)
        {
            var times = new string[count];
            for (var i = 0; i < count; i++)
            {
                times[i] = $"\"{date}T{10 + (i / 2)}:{(i % 2) * 30:00}:00\"";
            }

            return page.RouteAsync($"**/Services/AvailableSlots*date={date}", route => route.FulfillAsync(new()
            {
                ContentType = "application/json",
                Body = $"[{string.Join(',', times)}]",
            }));
        }

        private static Task WaitForSlideAsync(IPage page)
            => page.WaitForFunctionAsync("() => document.querySelector('.bookingContent').getAnimations({ subtree: true }).every(a => !(a instanceof CSSTransition))");

        private static Task<string> PositionAsync(ILocator locator)
            => locator.EvaluateAsync<string>(
                "e => { const box = e.getBoundingClientRect(); return Math.round(box.left) + ',' + Math.round(box.top + window.scrollY); }");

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
            private WebApplicationFactory<global::Program>? factory; // Playwright has a Program too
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

            public async Task BookAsync(int serviceId, DateTimeOffset start)
            {
                using var scope = this.factory!.Services.CreateScope();
                var user = await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync(Email);
                await scope.ServiceProvider.GetRequiredService<IAppointmentsService>().AddAsync(user!.Id, serviceId, start, false);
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
