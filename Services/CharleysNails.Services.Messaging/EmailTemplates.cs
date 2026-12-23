// Services/CharleysNails.Services.Messaging/EmailTemplates.cs

namespace CharleysNails.Services.Messaging;

using System;
using System.Globalization;
using System.Net;
using System.Text.Encodings.Web;

using CharleysNails.Data.Models;

/// <summary>
/// Subjects and HTML bodies of the app's emails, shared by the real and demo senders.
/// </summary>
internal static class EmailTemplates
{
    internal const string ConfirmEmailSubject = "Confirm your email";

    internal const string ConfirmNewEmailSubject = "Confirm your new email address";

    internal const string PasswordResetSubject = "Reset your password";

    internal const string BookingConfirmationSubject = "Your booking is confirmed";

    internal static string Link(string callbackUrl) =>
        $"<a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>";

    internal static string ConfirmEmailBody(string linkHtml) =>
        $"<p>Please confirm your account by {linkHtml}.</p>";

    internal static string ConfirmNewEmailBody(ApplicationUser user, string linkHtml) =>
        $"<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Please confirm your new email address by {linkHtml}.</p>";

    internal static string PasswordResetBody(ApplicationUser user, string linkHtml) =>
        $"<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Reset your password by {linkHtml}.</p>";

    internal static string BookingConfirmationBody(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor) =>
        $"<p>Hello {WebUtility.HtmlEncode(user.UserName)},</p><p>Your appointment for <strong>{WebUtility.HtmlEncode(serviceName)}</strong> at <strong>{WebUtility.HtmlEncode(salonName)}</strong> is confirmed for {scheduledFor.ToString("f", CultureInfo.InvariantCulture)}.</p>";
}
