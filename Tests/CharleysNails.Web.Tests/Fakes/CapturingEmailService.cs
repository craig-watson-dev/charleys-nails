// Tests/CharleysNails.Web.Tests/Fakes/CapturingEmailService.cs

namespace CharleysNails.Web.Tests.Fakes
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Messaging;

    /// <summary>
    /// Records emails instead of sending them. Optionally throws
    /// to simulate an email provider outage.
    /// </summary>
    public class CapturingEmailService : IEmailService
    {
        private readonly bool throwOnBookingConfirmation;

        public CapturingEmailService(bool throwOnBookingConfirmation = false)
        {
            this.throwOnBookingConfirmation = throwOnBookingConfirmation;
        }

        public List<BookingConfirmation> BookingConfirmations { get; } = new List<BookingConfirmation>();

        public List<string> ConfirmationLinks { get; } = new List<string>();

        public List<string> EmailChangeLinks { get; } = new List<string>();

        public List<string> PasswordResetLinks { get; } = new List<string>();

        public Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl)
        {
            this.ConfirmationLinks.Add(callbackUrl);

            return Task.CompletedTask;
        }

        public Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl)
        {
            this.EmailChangeLinks.Add(callbackUrl);

            return Task.CompletedTask;
        }

        public Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl)
        {
            this.PasswordResetLinks.Add(callbackUrl);

            return Task.CompletedTask;
        }

        public Task SendBookingConfirmationAsync(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor)
        {
            if (this.throwOnBookingConfirmation)
            {
                throw new InvalidOperationException("Simulated email outage.");
            }

            this.BookingConfirmations.Add(new BookingConfirmation(user.Email!, serviceName, salonName, scheduledFor));

            return Task.CompletedTask;
        }

        public record BookingConfirmation(string Email, string ServiceName, string SalonName, DateTime ScheduledFor);
    }
}
