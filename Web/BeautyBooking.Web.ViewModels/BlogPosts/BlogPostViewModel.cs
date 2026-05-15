namespace BeautyBooking.Web.ViewModels.BlogPosts
{
    using System;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a single blog post for display on the blog listing page.
    /// </summary>
    public class BlogPostViewModel : IMapFrom<BlogPost>
    {
        /// <summary>Gets or sets the unique blog post id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the title of the blog post.</summary>
        public string Title { get; set; }

        /// <summary>Gets or sets the author's name.</summary>
        public string Author { get; set; }

        /// <summary>Gets or sets the full text content of the blog post.</summary>
        public string Content { get; set; }

        /// <summary>Gets or sets the URL of the blog post's header image.</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the UTC date and time the post was published.</summary>
        public DateTime CreatedOn { get; set; }
    }
}
