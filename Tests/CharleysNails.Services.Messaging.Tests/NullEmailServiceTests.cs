// Tests/CharleysNails.Services.Messaging.Tests/NullEmailServiceTests.cs

namespace CharleysNails.Services.Messaging.Tests;

using System;
using System.Threading.Tasks;

using CharleysNails.Data.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Xunit;

/// <summary>
/// Verifies that <see cref="NullEmailService"/> completes all interface methods without throwing.
/// </summary>
public class NullEmailServiceTests
{
    /// <summary>
    /// All methods on <see cref="NullEmailService"/> should return a completed task without throwing,
    /// regardless of input, since the service is a silent no-op.
    /// </summary>
    [Fact]
    public async Task AllMethodsShouldCompleteWithoutThrowing()
    {
        IEmailService service = new NullEmailService();

        var user = new ApplicationUser
        {
            Email = "user@example.com",
            UserName = "user@example.com",
        };

        await ((IEmailSender)service).SendEmailAsync(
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
            user,
            "Manicure",
            "Charley's Nails",
            new DateTime(2026, 6, 6, 16, 0, 0, DateTimeKind.Utc));
    }
}
