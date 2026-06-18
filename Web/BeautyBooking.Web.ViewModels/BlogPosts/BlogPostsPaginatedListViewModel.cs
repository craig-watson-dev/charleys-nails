namespace BeautyBooking.Web.ViewModels.BlogPosts
{
    using BeautyBooking.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model for the paginated blog posts listing page.
    /// </summary>
    public class BlogPostsPaginatedListViewModel
    {
        /// <summary>Gets or sets the paginated collection of blog posts.</summary>
        public PaginatedList<BlogPostViewModel> BlogPosts { get; set; } = default!;
    }
}
