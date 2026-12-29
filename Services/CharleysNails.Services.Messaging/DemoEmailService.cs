// Services/CharleysNails.Services.Messaging/DemoEmailService.cs

namespace CharleysNails.Services.Messaging;

using System;
using System.Linq;
using System.Threading.Tasks;

using CharleysNails.Data;
using CharleysNails.Data.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Demo mode email service: never sends anything. Each email is stored for the public outbox
/// page instead, so account links (which carry security tokens) are left out.
/// </summary>
public class DemoEmailService : IEmailSender, IEmailService
{
    /// <summary>
    /// How many emails are kept; older ones are removed as new ones arrive.
    /// </summary>
    public const int MaxStoredEmails = 50;

    private const string HiddenLink = "clicking the link (hidden in the demo)";

    private readonly IServiceScopeFactory scopeFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="DemoEmailService"/> class.
    /// </summary>
    /// <param name="scopeFactory">
    /// Creates a separate database scope, so saving an email never saves the caller's pending changes.
    /// </param>
    public DemoEmailService(IServiceScopeFactory scopeFactory)
    {
        this.scopeFactory = scopeFactory;
    }

    /// <inheritdoc/>
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
        => this.StoreAsync(email, subject, EmailTemplates.Page("<p>The content of this email is hidden in the demo.</p>"));

    /// <inheritdoc/>
    public Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl)
        => this.StoreAsync(user.Email!, EmailTemplates.ConfirmEmailSubject, EmailTemplates.ConfirmEmailBody(user, HiddenLink));

    /// <inheritdoc/>
    public Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl)
        => this.StoreAsync(newEmail, EmailTemplates.ConfirmNewEmailSubject, EmailTemplates.ConfirmNewEmailBody(user, HiddenLink));

    /// <inheritdoc/>
    public Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl)
        => this.StoreAsync(user.Email!, EmailTemplates.PasswordResetSubject, EmailTemplates.PasswordResetBody(user, HiddenLink));

    /// <inheritdoc/>
    public Task SendBookingConfirmationAsync(ApplicationUser user, string serviceName, string salonName, DateTime scheduledFor)
        => this.StoreAsync(
            user.Email!,
            EmailTemplates.BookingConfirmationSubject,
            EmailTemplates.BookingConfirmationBody(user, serviceName, salonName, scheduledFor));

    private async Task StoreAsync(string toEmail, string subject, string htmlBody)
    {
        using var scope = this.scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        dbContext.DemoEmails.Add(new DemoEmail
        {
            ToEmail = toEmail,
            Subject = subject,
            HtmlBody = htmlBody,
            SentOn = DateTime.UtcNow,
        });

        await dbContext.SaveChangesAsync();

        dbContext.DemoEmails.RemoveRange(await dbContext.DemoEmails
            .OrderByDescending(x => x.Id)
            .Skip(MaxStoredEmails)
            .ToListAsync());

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request trimmed the same old emails first.
        }
    }
}
