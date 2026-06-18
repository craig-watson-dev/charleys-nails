namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Microsoft.AspNetCore.Mvc;

    public class LatestBlogPostsViewComponent : ViewComponent
    {
        private readonly IBlogPostsService blogPostsService;

        public LatestBlogPostsViewComponent(IBlogPostsService blogPostsService)
        {
            this.blogPostsService = blogPostsService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? count)
        {
            var viewModel = new BlogPostsListViewModel
            {
                BlogPosts = await this.blogPostsService.GetAllAsync(count),
            };

            return this.View(viewModel);
        }
    }
}
