namespace CharleysNails.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a blog post created via the admin dashboard.
    /// </summary>
    public class BlogPost : BaseDeletableModel<int>
    {
        /// <summary>Gets or sets the blog post title (max 60 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.TitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the full body content of the blog post (max 3500 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.ContentMaxLength)]
        public string Content { get; set; } = string.Empty;

        /// <summary>Gets or sets the author's display name (not a registered user — admin-entered string).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Author { get; set; } = string.Empty;

        /// <summary>Gets or sets the URL of the blog post's header image.</summary>
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
