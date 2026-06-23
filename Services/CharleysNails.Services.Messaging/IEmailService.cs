// Services/CharleysNails.Services.Messaging/IEmailService.cs

namespace CharleysNails.Services.Messaging;

using System;
using System.Threading.Tasks;

using CharleysNails.Data.Models;

/// <summary>
/// Defines typed transactional email operations for the application.
/// Implemented by <see cref="Brevo.BrevoEmailSender"/> when a Brevo API key is configured,
/// and by <see cref="NullEmailService"/> as a silent no-op fallback in development.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an account email-address confirmation email to a newly registered user.
    /// </summary>
    /// <param name="user">
    /// The user whose email address is to be confirmed.
    /// </param>
    /// <param name="callbackUrl">
    /// The email confirmation callback URL the user must visit to confirm their address.
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous send operation.</returns>
    Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl);

    /// <summary>
    /// Sends an email-change confirmation email when a user requests a new email address.
    /// </summary>
    /// <param name="user">
    /// The user changing their email address.
    /// </param>
    /// <param name="newEmail">
    /// The new email address to be confirmed.
    /// </param>
    /// <param name="callbackUrl">
    /// The email change confirmation callback URL the user must visit to confirm their new address.
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous send operation.</returns>
    Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl);

    /// <summary>
    /// Sends a password-reset email containing a secure reset link.
    /// </summary>
    /// <param name="user">
    /// The user requesting a password reset.
    /// </param>
    /// <param name="callbackUrl">
    /// The password-reset callback URL the user must visit to set a new password.
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous send operation.</returns>
    Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl);

    /// <summary>
    /// Sends a booking confirmation email after an appointment is created.
    /// </summary>
    /// <param name="user">
    /// The user who made the booking.
    /// </param>
    /// <param name="serviceName">
    /// The name of the booked service.
    /// </param>
    /// <param name="salonName">
    /// The name of the salon at which the appointment is scheduled.
    /// </param>
    /// <param name="scheduledFor">
    /// The date and time of the appointment.
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous send operation.</returns>
    Task SendBookingConfirmationAsync(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor);
}
