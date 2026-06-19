// Web/CharleysNails.Web.ViewModels/BlogPosts/BlogPostsListViewModel.cs
namespace CharleysNails.Web.ViewModels.BlogPosts
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing a collection of blog posts for display.
    /// </summary>
    public class BlogPostsListViewModel
    {
        /// <summary>
        /// Gets or sets the blog posts displayed on the page.
        /// </summary>
        public ICollection<BlogPostViewModel> BlogPosts { get; set; } =
            new List<BlogPostViewModel>();
    }
}
