namespace CharleysNails.Web.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using CharleysNails.Web.ViewModels.Common.Pagination;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Handles requests for browsing and viewing blog posts.
    /// </summary>
    public class BlogPostsController : BaseController
    {
        private readonly IBlogPostsService blogPostsService;

        /// <summary>
        /// Initializes a new instance of <see cref="BlogPostsController"/>.
        /// </summary>
        /// <param name="blogPostsService">Service for retrieving blog post data.</param>
        public BlogPostsController(IBlogPostsService blogPostsService)
        {
            this.blogPostsService = blogPostsService;
        }

        /// <summary>
        /// Displays a paged list of blog posts, optionally filtered to a single post by id.
        /// </summary>
        /// <param name="filterPostId">Optional blog post id to filter the listing to a single post.</param>
        /// <param name="pageNumber">The one-based page number to display.</param>
        public async Task<IActionResult> Index(
            int? filterPostId,
            int? pageNumber)
        {
            if (filterPostId != null)
            {
                var blogPost = await this.blogPostsService
                    .GetByIdAsync(filterPostId.Value);
                if (blogPost == null)
                {
                    return new StatusCodeResult(404);
                }
            }

            this.ViewData["CurrentFilterPost"] = filterPostId;

            int pageSize = PageSizesConstants.BlogPosts;
            var count = await this.blogPostsService.GetCountForPaginationAsync(filterPostId);
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);
            var pageIndex = Math.Clamp(pageNumber ?? 1, 1, Math.Max(totalPages, 1));

            var blogPosts = await this.blogPostsService
                .GetAllWithPagingAsync(filterPostId, pageSize, pageIndex);
            var blogPostsList = blogPosts.ToList();

            var viewModel = new BlogPostsPaginatedListViewModel
            {
                BlogPosts = new PaginatedList<BlogPostViewModel>(blogPostsList, count, pageIndex, pageSize),
            };

            if (this.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return this.PartialView("_BlogMainContent", viewModel);
            }

            return this.View(viewModel);
        }
    }
}
