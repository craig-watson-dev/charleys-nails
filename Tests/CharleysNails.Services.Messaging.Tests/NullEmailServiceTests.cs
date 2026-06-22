// Tests/CharleysNails.Services.Messaging.Tests/NullEmailServiceTests.cs //

namespace CharleysNails.Services.Messaging.Tests
{
    using System;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;
    using Xunit;

    /// <summary>
    /// Tests the no-op email service used when real email delivery is disabled.
    /// </summary>
    public class NullEmailServiceTests
    {
        /*
         * The null email service should safely accept all email operations
         * without throwing, sending, logging, or requiring external configuration.
         */

        [Fact]
        public async Task AllMethodsShouldCompleteWithoutThrowing()
        {
            var service = new NullEmailService();

            var user = new ApplicationUser
            {
                FirstName = "Test",
                Email = "user@example.com",
                UserName = "user@example.com",
            };

            var appointment = new AppointmentViewModel
            {
                UserEmail = "user@example.com",
                ServiceName = "Manicure",
                ServiceDurationMinutes = 30,
                HasNailArt = false,
                ScheduledFor = new DateTimeOffset(
                    2026,
                    6,
                    6,
                    16,
                    0,
                    0,
                    TimeSpan.Zero),
            };

            await service.SendEmailAsync(
                "user@example.com",
                "Subject",
                "<p>Body</p>");

            await service.SendEmailConfirmationAsync(
                user,
                "https://example.com/confirm");

            await service.SendPasswordResetAsync(
                user,
                "https://example.com/reset");

            await service.SendEmailChangeConfirmationAsync(
                user,
                "new@example.com",
                "https://example.com/change");

            await service.SendBookingConfirmationAsync(
                appointment,
                userFirstName: null);
        }
    }
}
