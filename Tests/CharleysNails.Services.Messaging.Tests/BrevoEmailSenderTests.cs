// Tests/CharleysNails.Services.Messaging.Tests/BrevoEmailSenderTests.cs //

namespace CharleysNails.Services.Messaging.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Messaging.Brevo;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.Extensions.Options;
    using Moq;
    using Moq.Protected;
    using Xunit;

    /// <summary>
    /// Tests Brevo email payload generation and HTTP delivery behavior.
    /// </summary>
    public class BrevoEmailSenderTests
    {
        private const string TestApiKey = "test-api-key";
        private const string TestSenderEmail = "sender@example.com";
        private const string TestCallbackUrl = "https://example.com/callback";
        private const string TestUserEmail = "user@example.com";
        private const string ConfirmEmailSubjectPrefix = "Confirm your email - ";
        private const string ResetPasswordSubjectPrefix = "Reset your password - ";
        private const string ConfirmNewEmailSubjectPrefix = "Confirm your new email - ";
        private const string AppointmentConfirmedSubjectPrefix = "Your appointment is confirmed — ";

        /*
         * These tests verify that identity-related email methods create the correct
         * Brevo HTTP request, including sender details, recipient details, subjects,
         * API headers, and callback URLs.
         */

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldPostToBrevoEndpointWithCorrectMethod()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(email: TestUserEmail),
                TestCallbackUrl);

            var request = calls[0].Request;

            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://api.brevo.com/v3/smtp/email", request.RequestUri!.ToString());
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldIncludeApiKeyHeader()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(email: TestUserEmail),
                TestCallbackUrl);

            var request = calls[0].Request;

            Assert.True(request.Headers.Contains("api-key"));
            Assert.Equal(TestApiKey, request.Headers.GetValues("api-key").First());
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldSendCorrectSenderToSubjectAndCallbackUrl()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(email: TestUserEmail),
                TestCallbackUrl);

            var root = ParseBody(calls[0].Body);

            Assert.Equal(TestSenderEmail, root.GetProperty("sender").GetProperty("email").GetString());
            Assert.Equal(GlobalConstants.SystemName, root.GetProperty("sender").GetProperty("name").GetString());
            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal(
                $"{ConfirmEmailSubjectPrefix}{GlobalConstants.SystemName}",
                root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendPasswordResetAsyncShouldSendCorrectSubjectAndCallbackUrl()
        {
            var (sender, calls) = CreateSender();

            await sender.SendPasswordResetAsync(
                UserWith(email: TestUserEmail),
                TestCallbackUrl);

            var root = ParseBody(calls[0].Body);

            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal(
                $"{ResetPasswordSubjectPrefix}{GlobalConstants.SystemName}",
                root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendEmailChangeConfirmationAsyncShouldSendToNewEmailNotCurrentEmail()
        {
            var (sender, calls) = CreateSender();
            var newEmail = "new@example.com";

            await sender.SendEmailChangeConfirmationAsync(
                UserWith(email: TestUserEmail),
                newEmail,
                TestCallbackUrl);

            var root = ParseBody(calls[0].Body);

            Assert.Equal(newEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal(
                $"{ConfirmNewEmailSubjectPrefix}{GlobalConstants.SystemName}",
                root.GetProperty("subject").GetString());
            Assert.Contains(TestCallbackUrl, root.GetProperty("htmlContent").GetString());
        }

        /*
         * These tests verify direct email sending through Brevo.
         */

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

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>"));

            Assert.Contains("400", exception.Message);
            Assert.Contains(errorBody, exception.Message);
        }

        /*
         * These tests verify greeting fallback behavior.
         */

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseFirstNameInGreetingWhenFirstNameIsSet()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: "Charlie", email: "charlie@example.com"),
                TestCallbackUrl);

            Assert.Contains("Hi Charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsNull()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: null, email: "charlie@example.com"),
                TestCallbackUrl);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendEmailConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsWhitespace()
        {
            var (sender, calls) = CreateSender();

            await sender.SendEmailConfirmationAsync(
                UserWith(firstName: "   ", email: "charlie@example.com"),
                TestCallbackUrl);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        /*
         * These tests verify booking-confirmation email behavior.
         */

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldPostToBrevoEndpointWithCorrectMethod()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail),
                userFirstName: null);

            var request = calls[0].Request;

            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://api.brevo.com/v3/smtp/email", request.RequestUri!.ToString());
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldSendCorrectRecipientSubjectAndServiceName()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceName: "Gel manicure"),
                userFirstName: null);

            var root = ParseBody(calls[0].Body);

            Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal(
                $"{AppointmentConfirmedSubjectPrefix}{GlobalConstants.SystemName}",
                root.GetProperty("subject").GetString());
            Assert.Contains("Gel manicure", root.GetProperty("htmlContent").GetString());
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseFirstNameInGreetingWhenFirstNameIsSet()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail),
                userFirstName: "Charlie");

            Assert.Contains("Hi Charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsNull()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: "charlie@example.com"),
                userFirstName: null);

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldUseEmailPrefixInGreetingWhenFirstNameIsWhitespace()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: "charlie@example.com"),
                userFirstName: "   ");

            Assert.Contains("Hi charlie,", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldIncludeNailArtNoteWhenHasNailArtIsTrue()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, hasNailArt: true),
                userFirstName: null);

            Assert.Contains("nail art add-on", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldNotIncludeNailArtNoteWhenHasNailArtIsFalse()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, hasNailArt: false),
                userFirstName: null);

            Assert.DoesNotContain("nail art add-on", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldShowTotalDurationIncludingNailArt()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceDurationMinutes: 45, hasNailArt: true),
                userFirstName: null);

            Assert.Contains("75 minutes", calls[0].Body);
        }

        [Fact]
        public async Task SendBookingConfirmationAsyncShouldShowBaseDurationWhenNoNailArt()
        {
            var (sender, calls) = CreateSender();

            await sender.SendBookingConfirmationAsync(
                BookingWith(email: TestUserEmail, serviceDurationMinutes: 60, hasNailArt: false),
                userFirstName: null);

            Assert.Contains("60 minutes", calls[0].Body);
        }

        /*
         * These tests verify optional reply-to behavior.
         */

        [Fact]
        public async Task SendEmailAsyncWhenReplyToEmailIsConfiguredShouldIncludeReplyToInPayload()
        {
            var (sender, calls) = CreateSender(replyToEmail: "charley@example.com");

            await sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>");

            var root = ParseBody(calls[0].Body);

            Assert.Equal(
                "charley@example.com",
                root.GetProperty("replyTo").GetProperty("email").GetString());
        }

        [Fact]
        public async Task SendEmailAsyncWhenReplyToEmailIsEmptyShouldNotIncludeReplyToInPayload()
        {
            var (sender, calls) = CreateSender(replyToEmail: string.Empty);

            await sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>");

            var root = ParseBody(calls[0].Body);

            Assert.False(root.TryGetProperty("replyTo", out _));
        }

        /*
         * Test helpers.
         */

        private static AppointmentViewModel BookingWith(
            string email = TestUserEmail,
            string serviceName = "Manicure",
            int serviceDurationMinutes = 30,
            bool hasNailArt = false)
            => new()
            {
                UserEmail = email,
                ServiceName = serviceName,
                ServiceDurationMinutes = serviceDurationMinutes,
                HasNailArt = hasNailArt,
                ScheduledFor = new DateTimeOffset(2026, 6, 6, 16, 0, 0, TimeSpan.Zero),
            };

        private static (BrevoEmailSender Sender, List<(HttpRequestMessage Request, string Body)> Calls) CreateSender(
            HttpStatusCode responseStatus = HttpStatusCode.Created,
            string responseBody = "",
            string replyToEmail = "")
        {
            var calls = new List<(HttpRequestMessage Request, string Body)>();
            var handlerMock = new Mock<HttpMessageHandler>();

            /*
             * Captures outgoing Brevo requests without making a real API call.
             */

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>(
                    async (request, _) =>
                    {
                        var body = await request.Content!.ReadAsStringAsync();

                        calls.Add((request, body));

                        return new HttpResponseMessage(responseStatus)
                        {
                            Content = new StringContent(responseBody),
                        };
                    });

            var client = new HttpClient(handlerMock.Object);

            var settings = Options.Create(
                new BrevoSettings
                {
                    ApiKey = TestApiKey,
                    SenderEmail = TestSenderEmail,
                    SenderName = GlobalConstants.SystemName,
                    ReplyToEmail = replyToEmail,
                });

            return (new BrevoEmailSender(client, settings), calls);
        }

        private static ApplicationUser UserWith(
            string? firstName = "",
            string email = TestUserEmail)
            => new()
            {
                FirstName = firstName ?? string.Empty,
                Email = email,
                UserName = email,
            };

        private static JsonElement ParseBody(string json)
            => JsonDocument.Parse(json).RootElement;
    }
}
