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

    internal static string ConfirmEmailBody(ApplicationUser user, string linkHtml) =>
        Page($"{Greeting(user)}<p>Please confirm your account by {linkHtml}.</p>");

    internal static string ConfirmNewEmailBody(ApplicationUser user, string linkHtml) =>
        Page($"{Greeting(user)}<p>Please confirm your new email address by {linkHtml}.</p>");

    internal static string PasswordResetBody(ApplicationUser user, string linkHtml) =>
        Page($"{Greeting(user)}<p>Reset your password by {linkHtml}.</p>");

    internal static string BookingConfirmationBody(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor) =>
        Page($"{Greeting(user)}<p>Your appointment for <strong>{WebUtility.HtmlEncode(serviceName)}</strong> at <strong>{WebUtility.HtmlEncode(salonName)}</strong> is confirmed for {scheduledFor.ToString("f", CultureInfo.InvariantCulture)}.</p>");

    /// <summary>
    /// Wraps an email's content in the site's look. Email programs that don't load web fonts show
    /// Arial. Outlook would show Times New Roman instead, so it is told to use Arial.
    /// </summary>
    /// <param name="contentHtml">The content of the email.</param>
    /// <returns>The whole HTML document.</returns>
    internal static string Page(string contentHtml) =>
        $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
        <meta charset="utf-8">
        <!--[if mso]><style>* { font-family: Arial, sans-serif !important; }</style><![endif]-->
        <!--[if !mso]><!--><style>@import url('https://fonts.googleapis.com/css?family=Montserrat:400,700');</style><!--<![endif]-->
        </head>
        <body>
        <div style="font-family: Montserrat, Arial, sans-serif; font-size: 14px; line-height: 1.6;">{{contentHtml}}</div>
        </body>
        </html>
        """;

    private static string Greeting(ApplicationUser user)
    {
        var name = string.IsNullOrWhiteSpace(user.FirstName) ? user.Email : user.FirstName.Trim();
        return $"<p>Hello {WebUtility.HtmlEncode(name)},</p>";
    }
}
