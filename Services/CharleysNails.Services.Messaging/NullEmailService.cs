// Services/CharleysNails.Services.Messaging/NullEmailService.cs
namespace CharleysNails.Services.Messaging
{
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Identity.UI.Services;

    /// <summary>
    /// No-op email service implementation used for local development,
    /// testing, or environments where email delivery is disabled.
    /// </summary>
    public class NullEmailService : IEmailSender, IEmailService
    {
        /// <inheritdoc/>
        public Task SendEmailAsync(
            string email,
            string subject,
            string htmlMessage)
            => Task.CompletedTask;

        /// <inheritdoc/>
        public Task SendEmailConfirmationAsync(
            ApplicationUser user,
            string callbackUrl)
            => Task.CompletedTask;

        /// <inheritdoc/>
        public Task SendPasswordResetAsync(
            ApplicationUser user,
            string callbackUrl)
            => Task.CompletedTask;

        /// <inheritdoc/>
        public Task SendEmailChangeConfirmationAsync(
            ApplicationUser user,
            string newEmail,
            string callbackUrl)
            => Task.CompletedTask;

        /// <inheritdoc/>
        public Task SendBookingConfirmationAsync(
            AppointmentViewModel appointment,
            string? userFirstName)
            => Task.CompletedTask;
    }
}
