namespace BeautyBooking.Web.Controllers
{
    using System.Diagnostics;
    using System.Threading.Tasks;

    using BeautyBooking.Services.Data.BlogPosts;
    using BeautyBooking.Web.ViewModels;
    using BeautyBooking.Web.ViewModels.Home;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Handles requests for the home page, privacy page, and error pages.
    /// </summary>
    public class HomeController : BaseController
    {
        private readonly IBlogPostsService blogPostsService;

        /// <summary>
        /// Initializes a new instance of <see cref="HomeController"/>.
        /// </summary>
        /// <param name="blogPostsService">Service for retrieving blog post data.</param>
        public HomeController(IBlogPostsService blogPostsService)
        {
            this.blogPostsService = blogPostsService;
        }

        /// <summary>
        /// Displays the home page.
        /// </summary>
        public IActionResult Index()
        {
            return this.View(new IndexViewModel());
        }

        /// <summary>
        /// Displays the privacy policy page.
        /// </summary>
        public IActionResult Privacy()
        {
            return this.View();
        }

        /// <summary>
        /// Displays the 404 Not Found error page.
        /// </summary>
        [Route("/Home/Error/404")]
        public IActionResult Error404()
        {
            return this.View();
        }

        /// <summary>
        /// Displays a generic error page for the given HTTP status code.
        /// </summary>
        /// <param name="code">The HTTP status code.</param>
        [Route("/Home/Error/{code:int}")]
        public IActionResult Error(int code)
        {
            // Could handle different codes here
            // or just return the default error view
            return this.View();
        }

        /// <summary>
        /// Displays the general error page with the current request id.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return this.View(
                new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
        }
    }
}
