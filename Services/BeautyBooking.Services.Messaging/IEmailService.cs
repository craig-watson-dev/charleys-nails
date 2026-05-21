namespace BeautyBooking.Services.Messaging
{
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Appointments;

    public interface IEmailService
    {
        Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl);

        Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl);

        Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl);

        Task SendBookingConfirmationAsync(AppointmentViewModel appointment, string? userFirstName);
    }
}
