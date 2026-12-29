// Tests/CharleysNails.Services.Messaging.Tests/BrevoEmailSenderTests.cs

namespace CharleysNails.Services.Messaging.Tests;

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
using Microsoft.Extensions.Logging.Abstractions;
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
        Assert.Equal("Confirm your email", root.GetProperty("subject").GetString());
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
        Assert.Equal("Reset your password", root.GetProperty("subject").GetString());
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
        Assert.Equal("Confirm your new email address", root.GetProperty("subject").GetString());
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
    public async Task SendEmailAsyncShouldLogErrorAndNotThrowWhenBrevoReturnsError()
    {
        var errorBody = "{\"code\":400,\"message\":\"Bad Request\"}";
        var (sender, _) = CreateSender(HttpStatusCode.BadRequest, errorBody);

        // Should not throw — log-and-swallow on send failure.
        await sender.SendEmailAsync(TestUserEmail, "Subject", "<p>Html</p>");
    }

    /*
     * These tests verify booking-confirmation email behavior.
     */

    [Fact]
    public async Task SendBookingConfirmationAsyncShouldPostToBrevoEndpointWithCorrectMethod()
    {
        var (sender, calls) = CreateSender();

        await sender.SendBookingConfirmationAsync(
            UserWith(email: TestUserEmail),
            "Manicure",
            "Charley's Nails",
            new DateTime(2026, 6, 6, 16, 0, 0, DateTimeKind.Utc));

        var request = calls[0].Request;

        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://api.brevo.com/v3/smtp/email", request.RequestUri!.ToString());
    }

    [Fact]
    public async Task SendBookingConfirmationAsyncShouldSendCorrectRecipientSubjectAndServiceName()
    {
        var (sender, calls) = CreateSender();

        await sender.SendBookingConfirmationAsync(
            UserWith(email: TestUserEmail),
            "Gel manicure",
            "Charley's Nails",
            new DateTime(2026, 6, 6, 16, 0, 0, DateTimeKind.Utc));

        var root = ParseBody(calls[0].Body);

        Assert.Equal(TestUserEmail, root.GetProperty("to")[0].GetProperty("email").GetString());
        Assert.Equal("Your booking is confirmed", root.GetProperty("subject").GetString());
        Assert.Contains("Gel manicure", root.GetProperty("htmlContent").GetString());
    }

    [Fact]
    public async Task SendBookingConfirmationAsyncShouldIncludeSalonName()
    {
        var (sender, calls) = CreateSender();

        await sender.SendBookingConfirmationAsync(
            UserWith(email: TestUserEmail),
            "Manicure",
            "Charley's Nails",
            new DateTime(2026, 6, 6, 16, 0, 0, DateTimeKind.Utc));

        var root = ParseBody(calls[0].Body);
        Assert.Contains("Charley&#39;s Nails", root.GetProperty("htmlContent").GetString());
    }

    [Fact]
    public async Task SendBookingConfirmationAsyncShouldSeparateBoldValuesFromSurroundingWords()
    {
        var (sender, calls) = CreateSender();

        await sender.SendBookingConfirmationAsync(
            UserWith(email: TestUserEmail),
            "Manicure",
            "Charley's Nails",
            new DateTime(2026, 6, 6, 16, 0, 0, DateTimeKind.Utc));

        var html = ParseBody(calls[0].Body).GetProperty("htmlContent").GetString();

        Assert.Contains("<strong>Manicure</strong> at <strong>", html);
        Assert.Contains("</strong> is confirmed for Saturday, 06 June 2026 4:00 PM.", html);
    }

    /*
     * These tests verify what every email shares: the site font and the greeting.
     */

    [Theory]
    [InlineData("Casey", "Hello Casey,")]
    [InlineData(" Casey ", "Hello Casey,")]
    [InlineData("<b>Casey</b>", "Hello &lt;b&gt;Casey&lt;/b&gt;,")]
    [InlineData("", "Hello user@example.com,")]
    [InlineData("  ", "Hello user@example.com,")]
    [InlineData(null, "Hello user@example.com,")]
    public async Task EveryEmailShouldUseTheSiteFontAndGreetByFirstName(string? firstName, string greeting)
    {
        var (sender, calls) = CreateSender();
        var user = UserWith();
        user.FirstName = firstName!;

        await sender.SendEmailConfirmationAsync(user, TestCallbackUrl);
        await sender.SendEmailChangeConfirmationAsync(user, "new@example.com", TestCallbackUrl);
        await sender.SendPasswordResetAsync(user, TestCallbackUrl);
        await sender.SendBookingConfirmationAsync(user, "Manicure", "Charley's Nails", new DateTime(2026, 6, 6, 16, 0, 0));

        Assert.Equal(4, calls.Count);
        Assert.All(calls, call =>
        {
            var html = ParseBody(call.Body).GetProperty("htmlContent").GetString();
            Assert.Contains($"<p>{greeting}</p>", html);
            Assert.Contains("font-family: Montserrat, Arial, sans-serif", html);
        });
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

        return (new BrevoEmailSender(client, settings, NullLogger<BrevoEmailSender>.Instance), calls);
    }

    private static ApplicationUser UserWith(string email = TestUserEmail)
        => new()
        {
            Email = email,
            UserName = email,
        };

    private static JsonElement ParseBody(string json)
        => JsonDocument.Parse(json).RootElement;
}
