// Services/CharleysNails.Services.Messaging/EmailAttachment.cs
namespace CharleysNails.Services.Messaging
{
    /// <summary>
    /// Represents a file attachment included with an outgoing email.
    /// </summary>
    public class EmailAttachment
    {
        /// <summary>
        /// Gets or sets the raw binary file content.
        /// </summary>
        public byte[] Content { get; set; } = [];

        /// <summary>
        /// Gets or sets the attachment file name.
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the MIME content type of the attachment.
        /// </summary>
        public string MimeType { get; set; } = string.Empty;
    }
}
