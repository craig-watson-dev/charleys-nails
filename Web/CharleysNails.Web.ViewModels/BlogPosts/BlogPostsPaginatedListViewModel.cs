// Web/CharleysNails.Web.ViewModels/BlogPosts/BlogPostsPaginatedListViewModel.cs
namespace CharleysNails.Web.ViewModels.BlogPosts
{
    using CharleysNails.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model containing a paginated collection of blog posts.
    /// </summary>
    public class BlogPostsPaginatedListViewModel
    {
        /// <summary>
        /// Gets or sets the paginated blog posts collection.
        /// </summary>
        public PaginatedList<BlogPostViewModel> BlogPosts { get; set; } = default!;
    }
}
