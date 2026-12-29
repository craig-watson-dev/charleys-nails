// Web/CharleysNails.Web.ViewModels/BlogPosts/BlogPostViewModel.cs
namespace CharleysNails.Web.ViewModels.BlogPosts
{
    using System;

    /// <summary>
    /// View model representing a single blog post for display.
    /// </summary>
    public class BlogPostViewModel
    {
        /// <summary>
        /// Gets or sets the blog post author name.
        /// </summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post content.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the blog post image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Pacific date and time when the blog post was published.
        /// </summary>
        public DateTime PublishedOn { get; set; }

        /// <summary>
        /// Gets or sets the blog post title.
        /// </summary>
        public string Title { get; set; } = string.Empty;
    }
}
