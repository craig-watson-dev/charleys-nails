//namespace CharleysNails.Web.Controllers
//{
//    using System.Diagnostics;
//    using System.Linq;
//    using System.Threading.Tasks;

//    using CharleysNails.Services.Data.BlogPosts;
//    using CharleysNails.Services.Data.SalonServicesServices;
//    using CharleysNails.Web.ViewModels;
//    using CharleysNails.Web.ViewModels.Home;
//    using Microsoft.AspNetCore.Mvc;

//    /// <summary>
//    /// Handles requests for the home page, privacy page, and error pages.
//    /// </summary>
//    public class HomeController : BaseController
//    {
//        private readonly IBlogPostsService blogPostsService;
//        private readonly ISalonServicesService salonServicesService;

//        /// <summary>
//        /// Initializes a new instance of <see cref="HomeController"/>.
//        /// </summary>
//        /// <param name="blogPostsService">Service for retrieving blog post data.</param>
//        /// <param name="salonServicesService">Service for retrieving salon-service data.</param>
//        public HomeController(
//            IBlogPostsService blogPostsService,
//            ISalonServicesService salonServicesService)
//        {
//            this.blogPostsService = blogPostsService;
//            this.salonServicesService = salonServicesService;
//        }

//        /// <summary>
//        /// Displays the home page with available services carousel.
//        /// </summary>
//        public async Task<IActionResult> Index()
//        {
//            var viewModel = new IndexViewModel
//            {
//                AvailableServices = (await this.salonServicesService.GetAvailableServicesAsync()).ToList(),
//            };
//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Displays the privacy policy page.
//        /// </summary>
//        public IActionResult Privacy()
//        {
//            return this.View();
//        }

//        /// <summary>
//        /// Displays the 404 Not Found error page.
//        /// </summary>
//        [Route("/Home/Error/404")]
//        public IActionResult Error404()
//        {
//            return this.View();
//        }

//        /// <summary>
//        /// Displays a generic error page for the given HTTP status code.
//        /// </summary>
//        /// <param name="code">The HTTP status code.</param>
//        [Route("/Home/Error/{code:int}")]
//        public IActionResult Error(int code)
//        {
//            // Could handle different codes here
//            // or just return the default error view
//            return this.View();
//        }

//        /// <summary>
//        /// Displays the general error page with the current request id.
//        /// </summary>
//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return this.View(
//                new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
//        }
//    }
//}
