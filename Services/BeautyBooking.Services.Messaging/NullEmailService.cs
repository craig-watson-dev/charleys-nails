namespace BeautyBooking.Services.Messaging
{
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Appointments;

    using Microsoft.AspNetCore.Identity.UI.Services;

    public class NullEmailService : IEmailSender, IEmailService
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
            => Task.CompletedTask;

        public Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl)
            => Task.CompletedTask;

        public Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl)
            => Task.CompletedTask;

        public Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl)
            => Task.CompletedTask;

        public Task SendBookingConfirmationAsync(AppointmentViewModel appointment, string? userFirstName)
            => Task.CompletedTask;
    }
}
