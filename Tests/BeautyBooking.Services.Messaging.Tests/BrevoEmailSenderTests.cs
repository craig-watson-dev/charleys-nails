namespace BeautyBooking.Services.Messaging.Tests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Messaging.Brevo;
    using BeautyBooking.Web.ViewModels.Appointments;

    using Microsoft.Extensions.Options;

    using Moq;
    using Moq.Protected;

    using Xunit;

    public class BrevoEmailSenderTests
    {
        private const string TestApiKey = "test-api-key";
        private const string TestSenderEmail = "sender@example.com";
        private const string TestSenderName = "Charley's Nails";
        private const string TestCallbackUrl = "https://example.com/callback";
        private const string TestUserEmail = "user@example.com";

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldPostToBrevoEndpointWithCorrectMethod()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(UserWith(email: TestUserEmail), TestCallbackUrl);

            var req = calls[0].Request;
            Assert.Equal("POST", req.Method.Method);
            Assert.Equal("https://api.brevo.com/v3/smtp/email", req.RequestUri!.ToString());
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldIncludeApiKeyHeader()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(UserWith(email: TestUserEmail), TestCallbackUrl);

            var req = calls[0].Request;
            Assert.True(req.Headers.Contains("api-key"));
            Assert.Equal(TestApiKey, System.Linq.Enumerable.First(req.Headers.GetValues("api-key")));
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldSendCorrectSenderToSubjectAndCallbackUrl()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(UserWith(email: TestUserEmail), TestCallbackUrl);

            var root = ParseBody(calls[0].Body);
            Assert.Equal(TestSenderEmail, root.GetProperty("sender").GetProperty("email").GetString());
            Assert.Equal(TestSenderName, root.GetProperty("sender").GetProperty("name").GetString());
            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Confirm your email — Charley's Nails", root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendPasswordResetAsyncShouldSendCorrectSubjectAndCallbackUrl()
        {
            var (sender, calls) = CreateSender();

            await sender.SendPasswordResetAsync(UserWith(email: TestUserEmail), TestCallbackUrl);

            var root = ParseBody(calls[0].Body);
            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Reset your password — Charley's Nails", root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendEmailChangeConfirmationAsyncShouldSendToNewEmailNotCurrentEmail()
        {
            var (sender, calls) = CreateSender();
            var newEmail = "new@example.com";

            await sender.SendEmailChangeConfirmationAsync(
                UserWith(email: TestUserEmail), newEmail, TestCallbackUrl);

            var root = ParseBody(calls[0].Body);
            Assert.Equal(newEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Confirm your new email — Charley's Nails", root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendEmailAsyncShouldPassThroughContentWithoutTemplateWrapping()
        {
            var (sender, calls) = CreateSender();
            var rawHtml = "<p>Raw content</p>";

            await sender.SendEmailAsync(TestUserEmail, "Direct subject", rawHtml);

            var root = ParseBody(calls[0].Body);
            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Direct subject", root.GetProperty("subject").GetString());
            Assert.Equal(rawHtml, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendEmailAsyncShouldThrowInvalidOperationExceptionWhenBrevoReturnsError()
        {
            var errorBody = "{\"code\":400,\"message\":\"Bad Request\"}";
            var (sender, _) = CreateSender(HttpStatusCode.BadRequest, errorBody);

            var ex = await Assert.ThrowsAsync<System.InvalidOperationException>(
                () => sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>"));

            Assert.Contains("400", ex.Message);
            Assert.Contains(errorBody, ex.Message);
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseFirstNameInGreetingWhenFirstNameIsSet()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: "Charlie", email: "charlie@example.com"), TestCallbackUrl);

            Assert.Contains("Hi Charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsNull()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: null, email: "charlie@example.com"), TestCallbackUrl);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsWhitespace()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: "   ", email: "charlie@example.com"), TestCallbackUrl);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldPostToBrevoEndpointWithCorrectMethod()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(BookingWith(email: TestUserEmail), null);

            var req = calls[0].Request;
            Assert.Equal("POST", req.Method.Method);
            Assert.Equal("https://api.brevo.com/v3/smtp/email", req.RequestUri!.ToString());
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldSendCorrectRecipientSubjectAndServiceName()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceName: "Gel manicure"), null);

            var root = ParseBody(calls[0].Body);
            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Your appointment is confirmed — Charley's Nails", root.GetProperty("subject").GetString());
            Assert.Contains("Gel manicure", root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseFirstNameInGreetingWhenFirstNameIsSet()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(BookingWith(email: TestUserEmail), "Charlie");

            Assert.Contains("Hi Charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsNull()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(BookingWith(email: "charlie@example.com"), null);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsWhitespace()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(BookingWith(email: "charlie@example.com"), "   ");

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldIncludeNailArtNoteWhenHasNailArtIsTrue()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, hasNailArt: true), null);

            Assert.Contains("nail art add-on", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldNotIncludeNailArtNoteWhenHasNailArtIsFalse()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, hasNailArt: false), null);

            Assert.DoesNotContain("nail art add-on", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldShowTotalDurationIncludingNailArt()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceDurationMinutes: 45, hasNailArt: true), null);

            Assert.Contains("75 minutes", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldShowBaseDurationWhenNoNailArt()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceDurationMinutes: 60, hasNailArt: false), null);

            Assert.Contains("60 minutes", calls[0].Body);
        }

        [Fact]
        public async Task SendEmailAsyncWhenReplyToEmailIsConfiguredShouldIncludeReplyToInPayload()
        {
            var (sender, calls) = CreateSender(replyToEmail: "charley@example.com");

            await sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>");

            var root = ParseBody(calls[0].Body);
            Assert.Equal("charley@example.com", root.GetProperty("replyTo").GetProperty("email").GetString());
        }

        [Fact]
        public async Task SendEmailAsyncWhenReplyToEmailIsEmptyShouldNotIncludeReplyToInPayload()
        {
            var (sender, calls) = CreateSender(replyToEmail: string.Empty);

            await sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>");

            var root = ParseBody(calls[0].Body);
            Assert.False(root.TryGetProperty("replyTo", out _));
        }

        private static AppointmentViewModel BookingWith(
            string email = TestUserEmail,
            string serviceName = "Manicure",
            int serviceDurationMinutes = 30,
            bool hasNailArt = false,
            string salonName = "Charley's Nails")
            => new AppointmentViewModel
            {
                UserEmail = email,
                ServiceName = serviceName,
                ServiceDurationMinutes = serviceDurationMinutes,
                HasNailArt = hasNailArt,
                SalonName = salonName,
                DateTime = new System.DateTimeOffset(2026, 6, 6, 16, 0, 0, System.TimeSpan.Zero),
            };

        private static (BrevoEmailSender Sender, List<(HttpRequestMessage Request, string Body)> Calls) CreateSender(
            HttpStatusCode responseStatus = HttpStatusCode.Created,
            string responseBody = "",
            string replyToEmail = "")
        {
            var calls = new List<(HttpRequestMessage, string)>();
            var handlerMock = new Mock<HttpMessageHandler>();

            // Use Returns (not Callback) so the body is read while the StringContent is still alive.
            // HttpClient disposes the request content after PostAsync returns, so reading it
            // in Callback (which fires before the response is returned) is the correct window.
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>(async (req, _) =>
                {
                    var body = await req.Content!.ReadAsStringAsync();
                    calls.Add((req, body));
                    return new HttpResponseMessage(responseStatus)
                    {
                        Content = new StringContent(responseBody),
                    };
                });

            var client = new HttpClient(handlerMock.Object);
            var settings = Options.Create(new BrevoSettings
            {
                ApiKey = TestApiKey,
                SenderEmail = TestSenderEmail,
                SenderName = TestSenderName,
                ReplyToEmail = replyToEmail,
            });

            return (new BrevoEmailSender(client, settings), calls);
        }

        private static ApplicationUser UserWith(string firstName = null, string email = TestUserEmail)
            => new ApplicationUser { FirstName = firstName, Email = email, UserName = email };

        private static JsonElement ParseBody(string json)
            => JsonDocument.Parse(json).RootElement;
    }
}
