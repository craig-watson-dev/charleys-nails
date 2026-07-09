// Web/CharleysNails.Web.ViewModels/BlogPosts/StaffBlogPostViewModel.cs
namespace CharleysNails.Web.ViewModels.BlogPosts
{
    /// <summary>
    /// View model used by staff to manage blog posts.
    /// </summary>
    public class StaffBlogPostViewModel
    {
        /// <summary>
        /// Gets or sets the blog post content.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the post is visible publicly.
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Gets or sets the blog post image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the blog post title.
        /// </summary>
        public string Title { get; set; } = string.Empty;
    }
}
