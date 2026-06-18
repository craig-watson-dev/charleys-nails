namespace BeautyBooking.Web.ViewModels.BlogPosts
{
    using System;

    /// <summary>
    /// View model representing a single blog post for display on the blog listing page.
    /// </summary>
    public class BlogPostViewModel
    {
        /// <summary>Gets or sets the unique blog post id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the title of the blog post.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the author's name.</summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>Gets or sets the full text content of the blog post.</summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>Gets or sets the URL of the blog post's header image.</summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets the UTC date and time the post was published.</summary>
        public DateTime CreatedOn { get; set; }
    }
}
