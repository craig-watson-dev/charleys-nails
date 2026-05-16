namespace BeautyBooking.Services.Messaging.Tests
{
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;

    using Xunit;

    public class NullEmailServiceTests
    {
        [Fact]
        public async Task AllMethodsShouldCompleteWithoutThrowing()
        {
            var service = new NullEmailService();
            var user = new ApplicationUser { Email = "user@example.com" };
            var appointment = new Appointment();

            await service.SendEmailAsync("user@example.com", "Subject", "<p>Body</p>");
            await service.SendEmailConfirmationAsync(user, "https://example.com/confirm");
            await service.SendPasswordResetAsync(user, "https://example.com/reset");
            await service.SendEmailChangeConfirmationAsync(user, "new@example.com", "https://example.com/change");
            await service.SendBookingConfirmationAsync(appointment);
        }
    }
}
