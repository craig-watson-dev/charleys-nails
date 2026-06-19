// Services/CharleysNails.Services.Messaging/IEmailService.cs
namespace CharleysNails.Services.Messaging
{
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;

    /// <summary>
    /// Defines high-level transactional email operations used by the application.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an account email confirmation message.
        /// </summary>
        /// <param name="user">The user requiring email confirmation.</param>
        /// <param name="callbackUrl">The email confirmation callback URL.</param>
        Task SendEmailConfirmationAsync(
            ApplicationUser user,
            string callbackUrl);

        /// <summary>
        /// Sends a password reset email.
        /// </summary>
        /// <param name="user">The user requesting the password reset.</param>
        /// <param name="callbackUrl">The password reset callback URL.</param>
        Task SendPasswordResetAsync(
            ApplicationUser user,
            string callbackUrl);

        /// <summary>
        /// Sends a confirmation email for an email address change request.
        /// </summary>
        /// <param name="user">The current application user.</param>
        /// <param name="newEmail">The new email address awaiting confirmation.</param>
        /// <param name="callbackUrl">the email change confirmation callback URL.</param>
        Task SendEmailChangeConfirmationAsync(
            ApplicationUser user,
            string newEmail,
            string callbackUrl);

        /// <summary>
        /// Sends an appointment booking confirmation email.
        /// </summary>
        /// <param name="appointment">The confirmed appointment details.</param>
        /// <param name="userFirstName">The preferred first name used in the email greeting.</param>
        Task SendBookingConfirmationAsync(
            AppointmentViewModel appointment,
            string? userFirstName);
    }
}
