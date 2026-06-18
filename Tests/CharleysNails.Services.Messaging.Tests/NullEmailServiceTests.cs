namespace CharleysNails.Services.Messaging.Tests
{
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;
    using Xunit;

    public class NullEmailServiceTests
    {
        [Fact]
        public async Task AllMethodsShouldCompleteWithoutThrowing()
        {
            var service = new NullEmailService();
            var user = new ApplicationUser { Email = "user@example.com" };
            var appointment = new AppointmentViewModel { UserEmail = "user@example.com" };

            await service.SendEmailAsync("user@example.com", "Subject", "<p>Body</p>");
            await service.SendEmailConfirmationAsync(user, "https://example.com/confirm");
            await service.SendPasswordResetAsync(user, "https://example.com/reset");
            await service.SendEmailChangeConfirmationAsync(user, "new@example.com", "https://example.com/change");
            await service.SendBookingConfirmationAsync(appointment, null);
        }
    }
}
