namespace BeautyBooking.Services.Messaging.Brevo
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.Encodings.Web;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Appointments;

    using Microsoft.AspNetCore.Identity.UI.Services;
    using Microsoft.Extensions.Options;

    /// <summary>
    /// Sends transactional email via the Brevo REST API (https://api.brevo.com/v3/smtp/email).
    /// Swap the provider by replacing this class and updating the DI registrations in Startup.cs.
    /// </summary>
    public class BrevoEmailSender : IEmailSender, IEmailService
    {
        private const string BrevoSmtpUrl = "https://api.brevo.com/v3/smtp/email";

        private readonly HttpClient httpClient;
        private readonly BrevoSettings settings;

        public BrevoEmailSender(HttpClient httpClient, IOptions<BrevoSettings> settings)
        {
            this.settings = settings.Value;
            this.httpClient = httpClient;
            this.httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            this.httpClient.DefaultRequestHeaders.Add("api-key", this.settings.ApiKey);
        }

        // Microsoft.AspNetCore.Identity.UI.Services.IEmailSender — consumed by all scaffolded Identity pages.
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
            => this.SendCoreAsync(email, subject, htmlMessage);

        // IEmailService — semantic, higher-level methods for application code.
        public Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl)
            => this.SendCoreAsync(
                user.Email!,
                "Confirm your email — Charley's Nails",
                BuildEmailConfirmationBody(user, callbackUrl));

        public Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl)
            => this.SendCoreAsync(
                user.Email!,
                "Reset your password — Charley's Nails",
                BuildPasswordResetBody(user, callbackUrl));

        public Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl)
            => this.SendCoreAsync(
                newEmail,
                "Confirm your new email — Charley's Nails",
                BuildEmailChangeBody(user, newEmail, callbackUrl));

        public Task SendBookingConfirmationAsync(AppointmentViewModel appointment, string? userFirstName)
            => this.SendCoreAsync(
                appointment.UserEmail!,
                "Your appointment is confirmed — Charley's Nails",
                BuildBookingConfirmationBody(appointment, userFirstName));

        private static string GetGreetingName(ApplicationUser user)
            => GetGreetingNameFromParts(user.FirstName, user.Email!);

        private static string GetGreetingNameFromParts(string? firstName, string email)
        {
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                return firstName;
            }

            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex] : email;
        }

        private static string BuildEmailConfirmationBody(ApplicationUser user, string callbackUrl)
        {
            var encodedUrl = HtmlEncoder.Default.Encode(callbackUrl);
            var encodedName = WebUtility.HtmlEncode(GetGreetingName(user));
            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="font-family:Arial,sans-serif;color:#333333;max-width:600px;margin:0 auto;padding:24px;">
                  <h2 style="color:#d946a8;">Charley's Nails</h2>
                  <p>Hi {encodedName},</p>
                  <p>Thanks for signing up! Click the button below to confirm your email address and activate your account.</p>
                  <p>
                    <a href="{encodedUrl}"
                       style="display:inline-block;padding:12px 24px;background-color:#d946a8;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:bold;">
                      Confirm my email
                    </a>
                  </p>
                  <p style="color:#666666;font-size:13px;">If you did not create an account, you can safely ignore this email.</p>
                </body>
                </html>
                """;
        }

        private static string BuildPasswordResetBody(ApplicationUser user, string callbackUrl)
        {
            var encodedUrl = HtmlEncoder.Default.Encode(callbackUrl);
            var encodedName = WebUtility.HtmlEncode(GetGreetingName(user));
            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="font-family:Arial,sans-serif;color:#333333;max-width:600px;margin:0 auto;padding:24px;">
                  <h2 style="color:#d946a8;">Charley's Nails</h2>
                  <p>Hi {encodedName},</p>
                  <p>We received a request to reset the password for your account. Click the button below to choose a new password.</p>
                  <p>
                    <a href="{encodedUrl}"
                       style="display:inline-block;padding:12px 24px;background-color:#d946a8;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:bold;">
                      Reset my password
                    </a>
                  </p>
                  <p style="color:#666666;font-size:13px;">If you did not request a password reset, you can safely ignore this email. Your password will not change.</p>
                  <p style="color:#666666;font-size:13px;">This link expires in 24 hours.</p>
                </body>
                </html>
                """;
        }

        private static string BuildBookingConfirmationBody(AppointmentViewModel appointment, string? userFirstName)
        {
            var name = WebUtility.HtmlEncode(GetGreetingNameFromParts(userFirstName, appointment.UserEmail!));
            var serviceName = WebUtility.HtmlEncode(appointment.ServiceName ?? "your service");
            var date = appointment.DateTime.ToString("dddd, MMMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture);
            var time = appointment.DateTime.ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
            var totalMinutes = appointment.ServiceDurationMinutes + (appointment.HasNailArt ? 30 : 0);
            var salonName = WebUtility.HtmlEncode(appointment.SalonName ?? "Charley's Nails");
            var salonAddress = string.IsNullOrWhiteSpace(appointment.SalonAddress)
                ? string.Empty
                : $"<p style=\"margin:4px 0;\">{WebUtility.HtmlEncode(appointment.SalonAddress)}</p>";
            var nailArtLine = appointment.HasNailArt
                ? "<p style=\"margin:4px 0;\"><em>Includes nail art add-on (+30 min)</em></p>"
                : string.Empty;

            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="font-family:Arial,sans-serif;color:#333333;max-width:600px;margin:0 auto;padding:24px;">
                  <h2 style="color:#d946a8;">Charley's Nails</h2>
                  <p>Hi {name},</p>
                  <p>Your appointment is confirmed. Here are the details:</p>
                  <div style="background-color:#fdf2f8;border-left:4px solid #d946a8;padding:16px 20px;margin:16px 0;border-radius:4px;">
                    <p style="margin:4px 0;"><strong>Service:</strong> {serviceName}</p>
                    <p style="margin:4px 0;"><strong>Date:</strong> {date}</p>
                    <p style="margin:4px 0;"><strong>Time:</strong> {time}</p>
                    <p style="margin:4px 0;"><strong>Duration:</strong> {totalMinutes} minutes</p>
                    {nailArtLine}
                    <p style="margin:12px 0 4px;"><strong>Location:</strong> {salonName}</p>
                    {salonAddress}
                  </div>
                  <p style="color:#666666;font-size:13px;">Need to reschedule or cancel? Reply to this email and we'll sort it out. (Self-service booking management coming soon.)</p>
                  <p style="color:#666666;font-size:13px;">We look forward to seeing you!</p>
                </body>
                </html>
                """;
        }

        private static string BuildEmailChangeBody(ApplicationUser user, string newEmail, string callbackUrl)
        {
            var encodedUrl = HtmlEncoder.Default.Encode(callbackUrl);
            var encodedName = WebUtility.HtmlEncode(GetGreetingName(user));
            var encodedNewEmail = WebUtility.HtmlEncode(newEmail);
            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="font-family:Arial,sans-serif;color:#333333;max-width:600px;margin:0 auto;padding:24px;">
                  <h2 style="color:#d946a8;">Charley's Nails</h2>
                  <p>Hi {encodedName},</p>
                  <p>We received a request to change the email address on your account to <strong>{encodedNewEmail}</strong>.</p>
                  <p>Click the button below to confirm this change.</p>
                  <p>
                    <a href="{encodedUrl}"
                       style="display:inline-block;padding:12px 24px;background-color:#d946a8;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:bold;">
                      Confirm new email
                    </a>
                  </p>
                  <p style="color:#666666;font-size:13px;">If you did not request this change, please contact us immediately.</p>
                </body>
                </html>
                """;
        }

        private async Task SendCoreAsync(string toEmail, string subject, string htmlBody)
        {
            var payload = new JsonObject
            {
                ["sender"] = new JsonObject
                {
                    ["email"] = this.settings.SenderEmail,
                    ["name"] = this.settings.SenderName,
                },
                ["to"] = new JsonArray(new JsonObject { ["email"] = toEmail }),
                ["subject"] = subject,
                ["htmlContent"] = htmlBody,
            };

            if (!string.IsNullOrWhiteSpace(this.settings.ReplyToEmail))
            {
                payload["replyTo"] = new JsonObject { ["email"] = this.settings.ReplyToEmail };
            }

            var json = payload.ToJsonString();
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await this.httpClient.PostAsync(BrevoSmtpUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(
                    $"Brevo API returned {(int)response.StatusCode}: {responseBody}");
            }
        }
    }
}
