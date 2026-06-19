// Data/CharleysNails.Data/Models/BlogPost.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a blog post published through the application.
    /// </summary>
    public class BlogPost : BaseModel<int>, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets the blog post title.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.TitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the URL-friendly slug used in blog post routing.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.SlugMaxLength)]
        public string Slug { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post content.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.ContentMaxLength)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post header image URL.
        /// </summary>
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC date and time when the blog post was published.
        /// </summary>
        public DateTime PublishedOn { get; set; }

        /// <summary>
        /// Gets or sets the id of the user who authored the blog post.
        /// </summary>
        [Required]
        public string AuthorId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the blog post has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the blog post was soft-deleted,
        /// or null if the blog post has not been deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the user who authored the blog post.
        /// </summary>
        public virtual ApplicationUser Author { get; set; } = null!;
    }
}
