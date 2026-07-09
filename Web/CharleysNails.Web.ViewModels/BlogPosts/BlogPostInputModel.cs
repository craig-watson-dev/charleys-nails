// Web/CharleysNails.Web.ViewModels/BlogPosts/BlogPostInputModel.cs
namespace CharleysNails.Web.ViewModels.BlogPosts
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common;

    /// <summary>
    /// Input model used when creating or editing a blog post.
    /// </summary>
    public class BlogPostInputModel : BaseInputModel
    {
        /// <summary>
        /// Gets or sets the blog post author name.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.NameMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Author,
            MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post content.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.ContentMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Content,
            MinimumLength = GlobalConstants.DataValidations.ContentMinLength)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the current blog image URL.
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Gets or sets the blog post title.
        /// </summary>
        [Required]
        [StringLength(
            GlobalConstants.DataValidations.TitleMaxLength,
            ErrorMessage = GlobalConstants.ErrorMessages.Title,
            MinimumLength = GlobalConstants.DataValidations.TitleMinLength)]
        public string Title { get; set; } = string.Empty;
    }
}
