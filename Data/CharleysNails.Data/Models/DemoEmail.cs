// Data/CharleysNails.Data/Models/DemoEmail.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// An email the app would have sent, kept for the demo mode outbox page.
    /// </summary>
    public class DemoEmail
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the recipient address.
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string ToEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the subject line.
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the HTML body.
        /// </summary>
        [Required]
        public string HtmlBody { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets when the email would have been sent (UTC).
        /// </summary>
        public DateTime SentOn { get; set; }
    }
}
