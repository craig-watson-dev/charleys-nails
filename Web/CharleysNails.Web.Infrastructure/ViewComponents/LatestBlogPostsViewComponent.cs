// Web/CharleysNails.Web.Infrastructure/ViewComponents/LatestBlogPostsViewComponent.cs //

namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// View component that displays the latest blog posts.
    /// </summary>
    public class LatestBlogPostsViewComponent : ViewComponent
    {
        private readonly IBlogPostsService blogPostsService;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="LatestBlogPostsViewComponent"/> class.
        /// </summary>
        /// <param name="blogPostsService">
        /// The blog posts service.
        /// </param>
        public LatestBlogPostsViewComponent(
            IBlogPostsService blogPostsService)
        {
            this.blogPostsService = blogPostsService;
        }

        /// <summary>
        /// Builds the latest blog posts view component.
        /// </summary>
        /// <param name="count">
        /// The maximum number of blog posts to display.
        /// </param>
        /// <returns>
        /// A rendered latest blog posts view component.
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync(int? count)
        {
            var blogPosts = await this.blogPostsService
                .GetAllAsync(count);

            var viewModel = new BlogPostsListViewModel
            {
                BlogPosts = blogPosts.ToList(),
            };

            return this.View(viewModel);
        }
    }
}