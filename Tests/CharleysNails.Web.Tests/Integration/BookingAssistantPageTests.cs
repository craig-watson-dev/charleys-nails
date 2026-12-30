// Tests/CharleysNails.Web.Tests/Integration/BookingAssistantPageTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Assistant;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.AspNetCore.WebUtilities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Xunit;

    /// <summary>
    /// The assistant's endpoint, and opening the booking form with a time already chosen.
    /// It is Saturday 15 December 2040. The Monday used is the 17th.
    /// </summary>
    public sealed class BookingAssistantPageTests : IDisposable
    {
        private const string AskUrl = "/BookingAssistant/Ask";
        private const string Email = "assistant-test@example.com";
        private const string FreeTime = "date=2040-12-17&time=14:30&nailArt=true";

        private static readonly OpenSlot Slot =
            new(2, "Gel Manicure", new DateTime(2040, 12, 17, 14, 30, 0), "Monday, 17 December 2040 2:30 PM", true);

        private readonly TestWebApplicationFactory root = new("Production");
        private readonly CapturingEmailService emails = new();
        private readonly FakeBookingAssistant assistant;
        private readonly WebApplicationFactory<Program> app;
        private BookingAssistantResult answer = new("Try <b>Monday</b>.", [Slot], false);

        public BookingAssistantPageTests()
        {
            this.assistant = new FakeBookingAssistant(() => this.answer);
            this.app = this.root
                .WithServices(emailService: this.emails, clock: new FakeClock(new DateTimeOffset(2040, 12, 15, 9, 0, 0, TimeSpan.Zero)))
                .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IBookingAssistant>();
                    services.AddSingleton<IBookingAssistant>(this.assistant);
                    services.AddSingleton<IStartupFilter, TestAddressFilter>();
                }));
        }

        public void Dispose()
        {
            this.app.Dispose();
            this.root.Dispose();
        }

        [Fact]
        public async Task AnAnswerShouldHaveTheReplyAndALinkForEachSlot()
        {
            var response = await this.app.CreateClient().PostWithTokenAsync(AskUrl, Message("gel nails Monday"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json", response.Content.Headers.ContentType!.MediaType);
            Assert.Equal(["gel nails Monday"], this.assistant.Messages);

            var json = await ReadJsonAsync(response);
            Assert.False(json.GetProperty("failed").GetBoolean());
            Assert.Equal("Try <b>Monday</b>.", json.GetProperty("reply").GetString());

            var slot = Assert.Single(json.GetProperty("slots").EnumerateArray());
            Assert.Equal("Gel Manicure · Monday, 17 December 2:30 PM with nail art", slot.GetProperty("label").GetString());
            var booking = slot.GetProperty("booking");
            Assert.Equal(2, booking.GetProperty("serviceId").GetInt32());
            Assert.Equal("17-12-2040", booking.GetProperty("date").GetString());
            Assert.Equal("2:30 PM", booking.GetProperty("time").GetString());
            Assert.True(booking.GetProperty("hasNailArt").GetBoolean());
            Assert.Equal(
                "/Services?openBooking=true&serviceId=2&date=2040-12-17&time=14%3A30&nailArt=true",
                slot.GetProperty("url").GetString());
        }

        [Fact]
        public async Task AMessageWithoutAnAntiforgeryTokenShouldBeRejected()
        {
            var response = await this.app.CreateClient().PostAsync(AskUrl, new FormUrlEncodedContent(Message("Monday?")));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Empty(this.assistant.Messages);
        }

        [Theory]
        [InlineData(0, HttpStatusCode.BadRequest)]
        [InlineData(300, HttpStatusCode.OK)]
        [InlineData(301, HttpStatusCode.BadRequest)]
        public async Task OnlyMessagesUpTo300CharactersShouldBeAnswered(int length, HttpStatusCode expected)
        {
            var response = await this.app.CreateClient().PostWithTokenAsync(AskUrl, Message(new string('a', length)));

            Assert.Equal(expected, response.StatusCode);
            Assert.Equal(expected == HttpStatusCode.OK ? 1 : 0, this.assistant.Messages.Count);
        }

        [Fact]
        public async Task EachVisitorShouldHaveALimitAndAllShouldShareAnother()
        {
            // The five rejected messages must not count towards the shared limit.
            var first = this.CreateClientAt("203.0.113.1");
            await this.AssertAnswersAsync(first, HttpStatusCode.OK, 5);
            await this.AssertAnswersAsync(first, HttpStatusCode.TooManyRequests, 5);
            Assert.Equal(5, this.assistant.Messages.Count);

            for (var i = 2; i <= 4; i++)
            {
                await this.AssertAnswersAsync(this.CreateClientAt($"203.0.113.{i}"), HttpStatusCode.OK, 5);
            }

            var last = this.CreateClientAt("203.0.113.5");
            await this.AssertAnswersAsync(last, HttpStatusCode.TooManyRequests, 1);

            Assert.Equal(20, this.assistant.Messages.Count);
            Assert.Equal(HttpStatusCode.OK, (await last.GetAsync("/Services")).StatusCode);
        }

        [Fact]
        public async Task ASignedInVisitorShouldBeLimitedByUserAndNotByAddress()
        {
            var client = await this.SignInAsync();
            client.DefaultRequestHeaders.Add(TestAddressFilter.Header, "203.0.113.1");
            await this.AssertAnswersAsync(client, HttpStatusCode.OK, 5);

            client.DefaultRequestHeaders.Remove(TestAddressFilter.Header);
            client.DefaultRequestHeaders.Add(TestAddressFilter.Header, "203.0.113.2");
            await this.AssertAnswersAsync(client, HttpStatusCode.TooManyRequests, 1);

            await this.AssertAnswersAsync(this.CreateClientAt("203.0.113.1"), HttpStatusCode.OK, 1);
        }

        [Fact]
        public async Task AFailureShouldOnlySayThatItFailed()
        {
            this.answer = BookingAssistantResult.Failure("Not for the page.");

            var response = await this.app.CreateClient().PostWithTokenAsync(AskUrl, Message("Monday?"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("{\"failed\":true}", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task WithoutAnApiKeyTheRealAssistantShouldFail()
        {
            using var factory = new TestWebApplicationFactory("Production");
            using var withoutKey = factory.WithWebHostBuilder(b => b.UseSetting("Anthropic:ApiKey", string.Empty));

            var response = await withoutKey.CreateClient().PostWithTokenAsync(AskUrl, Message("Monday?"));

            Assert.True((await ReadJsonAsync(response)).GetProperty("failed").GetBoolean());
        }

        [Fact]
        public async Task TheAssistantShouldBeInsideTheBookingPanel()
        {
            var page = WebUtility.HtmlDecode(await this.app.CreateClient().GetStringAsync("/Services"));

            var box = page.IndexOf("id=\"bookingAssistantForm\"", StringComparison.Ordinal);
            Assert.InRange(
                box,
                page.IndexOf("id=\"bookingFormPanel\"", StringComparison.Ordinal),
                page.IndexOf("id=\"bookingAppointmentForm\"", StringComparison.Ordinal));
            Assert.Contains("maxlength=\"300\"", page[box..], StringComparison.Ordinal);
            Assert.Contains("The assistant isn't available right now.", page, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFreeTimeShouldBeFilledIn()
        {
            var client = await this.SignInAsync();
            var id = await this.GetServiceIdAsync();

            var prefill = GetPrefill(await client.GetStringAsync($"/Services?openBooking=true&serviceId={id}&{FreeTime}"));

            Assert.NotNull(prefill);
            Assert.Equal(id, prefill.Value.GetProperty("serviceId").GetInt32());
            Assert.Equal("17-12-2040", prefill.Value.GetProperty("date").GetString());
            Assert.Equal("2:30 PM", prefill.Value.GetProperty("time").GetString());
            Assert.True(prefill.Value.GetProperty("hasNailArt").GetBoolean());
        }

        [Theory]
        [InlineData("serviceId=9999&" + FreeTime)]
        [InlineData("serviceId=abc&" + FreeTime)]
        [InlineData(FreeTime)]
        [InlineData("serviceId={id}&date=2040-12-17")]
        [InlineData("serviceId={id}&date=2040-13-45&time=14:30")]
        [InlineData("serviceId={id}&date=2040-12-14&time=14:30")] // past
        [InlineData("serviceId={id}&date=2040-12-16&time=14:30")] // closed on Sunday
        [InlineData("serviceId={id}&date=9999-12-31&time=23:59")]
        [InlineData("serviceId={id}&date=2040-12-17&time=14:10")] // not a start time
        [InlineData("serviceId={id}&date=2040-12-17&time=<script>")]
        [InlineData("serviceId={id}&date=2040-12-17&time=18:30&nailArt=true")] // too late with nail art
        [InlineData("serviceId={id}&date=2040-12-17&time=14:30&nailArt=maybe")]
        public async Task AnInvalidTimeShouldBeIgnored(string query)
        {
            var url = "/Services?openBooking=true&" + query.Replace("{id}", (await this.GetServiceIdAsync()).ToString());

            // Signed out, so this also proves that only a free time leads to the login page.
            var response = await this.CreateClientWithoutRedirects().GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Null(GetPrefill(await response.Content.ReadAsStringAsync()));
        }

        // The calendar has no last day, so the assistant's limit of 60 days must not apply.
        [Fact]
        public async Task AFreeTimeFarAheadShouldBeFilledIn()
        {
            var client = await this.SignInAsync();
            var id = await this.GetServiceIdAsync();

            var prefill = GetPrefill(await client.GetStringAsync($"/Services?openBooking=true&serviceId={id}&date=2041-06-03&time=14:30"));

            Assert.Equal("03-06-2041", prefill!.Value.GetProperty("date").GetString());
            Assert.Equal("2:30 PM", prefill.Value.GetProperty("time").GetString());
        }

        // The page then says that the time was just booked.
        [Fact]
        public async Task ATimeThatIsTakenDuringLoginShouldBeLeftOut()
        {
            await this.app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var id = await this.GetServiceIdAsync();
            var login = await this.BookSignedOutAsync(id);
            using (var scope = this.app.Services.CreateScope())
            {
                var userId = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                    .Users.Where(u => u.Email == Email).Select(u => u.Id).SingleAsync();
                await scope.ServiceProvider.GetRequiredService<IAppointmentsService>()
                    .AddAsync(userId, id, new DateTimeOffset(Slot.Start, TimeSpan.Zero), true);
            }

            var response = await this.app.CreateClient().PostFormAsync(login, LoginFields());

            Assert.Equal("/Services", response.RequestMessage!.RequestUri!.AbsolutePath);
            var prefill = GetPrefill(await response.Content.ReadAsStringAsync());
            Assert.NotNull(prefill);
            Assert.Equal(id, prefill.Value.GetProperty("serviceId").GetInt32());
            Assert.Equal("17-12-2040", prefill.Value.GetProperty("date").GetString());
            Assert.Equal(string.Empty, prefill.Value.GetProperty("time").GetString());
            Assert.True(prefill.Value.GetProperty("hasNailArt").GetBoolean());
        }

        [Fact]
        public async Task ASignedOutVisitorShouldReturnToTheChosenTimeAfterLoggingIn()
        {
            await this.app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var url = $"/Services?openBooking=true&serviceId={await this.GetServiceIdAsync()}&{FreeTime}";

            var redirect = await this.CreateClientWithoutRedirects().GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, redirect.StatusCode);
            var login = redirect.Headers.Location!.PathAndQuery;
            Assert.Equal("/Identity/Account/Login?ReturnUrl=" + Uri.EscapeDataString(url), login, ignoreCase: true);

            var response = await this.app.CreateClient().PostFormAsync(login, new Dictionary<string, string>
            {
                ["Input.Email"] = Email,
                ["Input.Password"] = AccountTestExtensions.Password,
                ["Input.RememberMe"] = "false",
            });

            Assert.Equal(url, response.RequestMessage!.RequestUri!.PathAndQuery);
            Assert.NotNull(GetPrefill(await response.Content.ReadAsStringAsync()));
        }

        [Fact]
        public async Task ASignedOutBookingShouldReturnToTheFilledInFormAfterLoggingIn()
        {
            await this.app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);

            var login = await this.BookSignedOutAsync(await this.GetServiceIdAsync());
            var response = await this.app.CreateClient().PostFormAsync(login, LoginFields());

            await this.AssertFilledInAsync(response);
            Assert.Equal(0, await this.CountAppointmentsAsync());
        }

        // Registering needs a confirmed email address, so the choices also go through the email.
        [Fact]
        public async Task ASignedOutBookingShouldReturnToTheFilledInFormAfterRegistering()
        {
            var client = this.app.CreateClient();
            var login = await this.BookSignedOutAsync(await this.GetServiceIdAsync());

            // A mistake on either page must not lose the choices.
            var failedLogin = await client.PostFormAsync(login, LoginFields());
            var register = GetLink(await failedLogin.Content.ReadAsStringAsync(), "/Identity/Account/Register\\?returnUrl");
            var fields = new Dictionary<string, string>
            {
                ["Input.FirstName"] = "Casey",
                ["Input.LastName"] = "Customer",
                ["Input.PhoneNumber"] = "555-0123",
                ["Input.Email"] = Email,
                ["Input.Password"] = AccountTestExtensions.Password,
                ["Input.ConfirmPassword"] = "different",
            };
            var failedRegister = await client.PostFormAsync(register, fields);
            var action = WebUtility.HtmlDecode(Regex.Match(
                await failedRegister.Content.ReadAsStringAsync(), "<form[^>]* action=\"(/Identity/Account/Register[^\"]*)\"").Groups[1].Value);
            Assert.Equal(register, action, ignoreCase: true);

            fields["Input.ConfirmPassword"] = AccountTestExtensions.Password;
            await client.PostFormAsync(action, fields);
            var confirmed = await client.GetStringAsync(Assert.Single(this.emails.ConfirmationLinks));
            var response = await client.PostFormAsync(GetLink(confirmed, "/Identity/Account/Login\\?returnUrl"), LoginFields());

            await this.AssertFilledInAsync(response);
        }

        [Fact]
        public async Task AConfirmationLinkShouldNotLeadToAnotherSite()
        {
            var userId = await this.app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName, emailConfirmed: false);
            using var scope = this.app.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var token = await users.GenerateEmailConfirmationTokenAsync((await users.FindByIdAsync(userId))!);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var page = await this.app.CreateClient().GetStringAsync(
                $"/Identity/Account/ConfirmEmail?userId={userId}&code={code}&returnUrl=https%3A%2F%2Fevil.example");

            Assert.Contains("Thank you for confirming your email.", page, StringComparison.Ordinal);
            Assert.Contains("id=\"login-link\"", page, StringComparison.Ordinal);
            Assert.DoesNotContain("evil.example", page, StringComparison.Ordinal);
        }

        // Also without an antiforgery token, for example when the login ended while the form was open.
        [Theory]
        [InlineData("1", "17-12-2040", "2:30 PM", "true", "&serviceId=1&date=2040-12-17&time=14%3A30&nailArt=true")]
        [InlineData("1", "17-12-2040", "", "", "&serviceId=1&date=2040-12-17&nailArt=false")]
        [InlineData("abc", "<b>", "&x=1", "<b>", "&nailArt=false")]
        [InlineData("", "", "", "", "&nailArt=false")]
        public async Task ASignedOutBookingShouldOnlyKeepChoicesInTheRightFormat(
            string serviceId, string date, string time, string nailArt, string expected)
        {
            var response = await this.CreateClientWithoutRedirects().PostAsync(
                "/Services/BookAppointment",
                new FormUrlEncodedContent(BookingFields(serviceId, date, time, nailArt)));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(
                "/Identity/Account/Login?ReturnUrl=" + Uri.EscapeDataString("/Services?openBooking=true" + expected),
                response.Headers.Location!.PathAndQuery,
                ignoreCase: true);
        }

        private static Dictionary<string, string> BookingFields(string serviceId, string date, string time, string nailArt) => new()
        {
            ["ServiceId"] = serviceId,
            ["Date"] = date,
            ["Time"] = time,
            ["HasNailArt"] = nailArt,
        };

        private static Dictionary<string, string> LoginFields() => new()
        {
            ["Input.Email"] = Email,
            ["Input.Password"] = AccountTestExtensions.Password,
            ["Input.RememberMe"] = "false",
        };

        private static string GetLink(string page, string path)
        {
            var match = Regex.Match(page, $"href=\"({path}[^\"]*)\"", RegexOptions.IgnoreCase);
            Assert.True(match.Success, "No link to " + path);
            return WebUtility.HtmlDecode(match.Groups[1].Value);
        }

        private static Dictionary<string, string> Message(string text) => new() { ["message"] = text };

        private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
            => JsonSerializer.Deserialize<JsonElement>(await response.Content.ReadAsStringAsync());

        // What the page's script fills in, or null if nothing.
        private static JsonElement? GetPrefill(string page)
        {
            Assert.Contains("id=\"bookingFormPanel\"", page, StringComparison.Ordinal);
            var match = Regex.Match(page, "data-prefill=\"([^\"]*)\"");
            Assert.True(match.Success);
            return match.Groups[1].Length > 0 ? JsonSerializer.Deserialize<JsonElement>(WebUtility.HtmlDecode(match.Groups[1].Value)) : null;
        }

        private async Task AssertAnswersAsync(HttpClient client, HttpStatusCode expected, int count)
        {
            for (var i = 0; i < count; i++)
            {
                Assert.Equal(expected, (await client.PostWithTokenAsync(AskUrl, Message("Monday?"))).StatusCode);
            }
        }

        private async Task<HttpClient> SignInAsync()
        {
            await this.app.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            return await this.app.SignInAsync(Email);
        }

        private HttpClient CreateClientWithoutRedirects()
            => this.app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        private HttpClient CreateClientAt(string address)
        {
            var client = this.app.CreateClient();
            client.DefaultRequestHeaders.Add(TestAddressFilter.Header, address);
            return client;
        }

        // A 30-minute service.
        /// <summary>
        /// Submits the booking form signed out, and returns the login page's address.
        /// </summary>
        private async Task<string> BookSignedOutAsync(int serviceId)
        {
            var response = await this.CreateClientWithoutRedirects().PostWithTokenAsync(
                "/Services/BookAppointment",
                BookingFields(serviceId.ToString(), "17-12-2040", "2:30 PM", "true"));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            return response.Headers.Location!.PathAndQuery;
        }

        private async Task AssertFilledInAsync(HttpResponseMessage response)
        {
            Assert.Equal("/Services", response.RequestMessage!.RequestUri!.AbsolutePath);
            var prefill = GetPrefill(await response.Content.ReadAsStringAsync());
            Assert.NotNull(prefill);
            Assert.Equal(await this.GetServiceIdAsync(), prefill.Value.GetProperty("serviceId").GetInt32());
            Assert.Equal("17-12-2040", prefill.Value.GetProperty("date").GetString());
            Assert.Equal("2:30 PM", prefill.Value.GetProperty("time").GetString());
            Assert.True(prefill.Value.GetProperty("hasNailArt").GetBoolean());
        }

        private async Task<int> CountAppointmentsAsync()
        {
            using var scope = this.app.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Appointments.CountAsync();
        }

        private async Task<int> GetServiceIdAsync()
        {
            using var scope = this.app.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                .Services.Where(s => s.Name == "Manicure").Select(s => s.Id).SingleAsync();
        }

        /// <summary>
        /// Lets a test choose the visitor's IP address, which the test server otherwise leaves empty.
        /// </summary>
        private sealed class TestAddressFilter : IStartupFilter
        {
            public const string Header = "X-Test-Address";

            public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => builder =>
            {
                builder.Use((context, following) =>
                {
                    if (IPAddress.TryParse(context.Request.Headers[Header], out var address))
                    {
                        context.Connection.RemoteIpAddress = address;
                    }

                    return following(context);
                });
                next(builder);
            };
        }
    }
}
