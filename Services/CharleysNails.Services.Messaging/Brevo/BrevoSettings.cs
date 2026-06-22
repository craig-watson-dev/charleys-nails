// Services/CharleysNails.Services.Messaging/Brevo/BrevoSettings.cs
namespace CharleysNails.Services.Messaging.Brevo
{
    /// <summary>
    /// Configuration settings used for Brevo transactional email integration.
    /// </summary>
    public class BrevoSettings
    {
        /// <summary>
        /// Gets or sets the Brevo API key.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the default reply-to email address.
        /// </summary>
        public string ReplyToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the sender email address used for outgoing emails.
        /// </summary>
        public string SenderEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the sender display name used for outgoing emails.
        /// </summary>
        public string SenderName { get; set; } = string.Empty;
    }
}
