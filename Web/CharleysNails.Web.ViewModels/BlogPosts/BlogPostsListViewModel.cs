namespace CharleysNails.Web.ViewModels.BlogPosts
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for a non-paginated list of blog posts.
    /// </summary>
    public class BlogPostsListViewModel
    {
        /// <summary>Gets or sets the collection of blog posts to display.</summary>
        public IEnumerable<BlogPostViewModel> BlogPosts { get; set; } = new List<BlogPostViewModel>();
    }
}
