// Services/CharleysNails.Services.Messaging/Brevo/BrevoEmailSender.cs

namespace CharleysNails.Services.Messaging.Brevo;

using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

using CharleysNails.Data.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Sends transactional email via the Brevo REST API (https://api.brevo.com/v3/smtp/email).
/// Uses a typed <see cref="HttpClient"/> registered via <c>AddHttpClient&lt;BrevoEmailSender&gt;()</c>.
/// On send failure, logs the error and returns silently so that the calling Identity flow
/// (registration, password reset, email change) is not hard-failed by a transient email outage.
/// </summary>
public class BrevoEmailSender : IEmailSender, IEmailService
{
    private readonly HttpClient httpClient;
    private readonly IOptions<BrevoSettings> settings;
    private readonly ILogger<BrevoEmailSender> logger;

    /// <summary>
    /// Initialises a new instance of <see cref="BrevoEmailSender"/>.
    /// </summary>
    /// <param name="httpClient">
    /// Typed <see cref="HttpClient"/> with the Brevo base address and API key header pre-configured
    /// by <c>AddHttpClient&lt;BrevoEmailSender&gt;()</c> in <c>Program.cs</c>.
    /// </param>
    /// <param name="settings">
    /// Brevo sender settings bound from the <c>Brevo</c> configuration section.
    /// </param>
    /// <param name="logger">
    /// Logger for recording send failures without propagating exceptions to callers.
    /// </param>
    public BrevoEmailSender(
        HttpClient httpClient,
        IOptions<BrevoSettings> settings,
        ILogger<BrevoEmailSender> logger)
    {
        this.httpClient = httpClient;
        this.settings = settings;
        this.logger = logger;

        this.httpClient.BaseAddress = new Uri("https://api.brevo.com/v3/");
        this.httpClient.DefaultRequestHeaders.Add("accept", "application/json");
        this.httpClient.DefaultRequestHeaders.Add("api-key", settings.Value.ApiKey);
    }

    /// <inheritdoc/>
    public Task SendEmailAsync(string email, string subject, string htmlMessage) =>
        this.SendCoreAsync(subject, email, htmlMessage, CancellationToken.None);

    /// <inheritdoc/>
    public Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl) =>
        this.SendCoreAsync(
            "Confirm your email",
            user.Email!,
            $"""<p>Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.</p>""",
            CancellationToken.None);

    /// <inheritdoc/>
    public Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl) =>
        this.SendCoreAsync(
            "Confirm your new email address",
            newEmail,
            $"""<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Please confirm your new email address by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.</p>""",
            CancellationToken.None);

    /// <inheritdoc/>
    public Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl) =>
        this.SendCoreAsync(
            "Reset your password",
            user.Email!,
            $"""<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.</p>""",
            CancellationToken.None);

    /// <inheritdoc/>
    public Task SendBookingConfirmationAsync(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor) =>
        this.SendCoreAsync(
            "Your booking is confirmed",
            user.Email!,
            $"""<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Your appointment for <strong>{WebUtility.HtmlEncode(serviceName)}</strong> at <strong>{WebUtility.HtmlEncode(salonName)}</strong> is confirmed for {scheduledFor.ToString("f", CultureInfo.InvariantCulture)}.</p>""",
            CancellationToken.None);

    /// <summary>
    /// Builds and posts the Brevo SMTP payload. On HTTP failure, logs the status code and
    /// response body, then returns without throwing so callers are not hard-failed.
    /// </summary>
    /// <param name="subject">
    /// The email subject line.
    /// </param>
    /// <param name="toEmail">
    /// The recipient email address.
    /// </param>
    /// <param name="htmlBody">
    /// The HTML body of the email.
    /// </param>
    /// <param name="cancellationToken">
    /// Token used to cancel the HTTP request.
    /// </param>
    private async Task SendCoreAsync(
        string subject,
        string toEmail,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        var brevoSettings = this.settings.Value;

        var payload = new JsonObject
        {
            ["sender"] = new JsonObject
            {
                ["name"] = brevoSettings.SenderName,
                ["email"] = brevoSettings.SenderEmail,
            },
            ["to"] = new JsonArray
            {
                new JsonObject { ["email"] = toEmail },
            },
            ["subject"] = subject,
            ["htmlContent"] = htmlBody,
        };

        if (!string.IsNullOrEmpty(brevoSettings.ReplyToEmail))
        {
            payload["replyTo"] = new JsonObject { ["email"] = brevoSettings.ReplyToEmail };
        }

        HttpResponseMessage response;

        try
        {
            response = await this.httpClient.PostAsync(
                "smtp/email",
                new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json"),
                cancellationToken);
        }
        catch (Exception ex)
        {
            this.logger.LogError(
                ex,
                "BrevoEmailSender: HTTP request failed for subject '{Subject}'.",
                subject);

            return;
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            this.logger.LogError(
                "BrevoEmailSender: API returned {StatusCode} for subject '{Subject}'. Response: {Body}",
                (int)response.StatusCode,
                subject,
                body);
        }
    }
}
