//namespace CharleysNails.Web.Controllers
//{
//    using System.Collections.Generic;
//    using System.Linq;
//    using System.Threading.Tasks;

//    using CharleysNails.Services.Data.Salons;
//    using CharleysNails.Web.ViewModels.Common.Pagination;
//    using CharleysNails.Web.ViewModels.Salons;
//    using Microsoft.AspNetCore.Mvc;

//    /// <summary>
//    /// Handles requests for browsing salons and viewing salon details.
//    /// </summary>
//    public class SalonsController : BaseController
//    {
//        private readonly ISalonsService salonsService;

//        /// <summary>
//        /// Initializes a new instance of <see cref="SalonsController"/>.
//        /// </summary>
//        /// <param name="salonsService">Service for retrieving salon data.</param>
//        public SalonsController(ISalonsService salonsService)
//        {
//            this.salonsService = salonsService;
//        }

//        /// <summary>
//        /// Displays a filtered and paged list of salons.
//        /// </summary>
//        /// <param name="currentFilter">The search string carried over from the previous page request.</param>
//        /// <param name="searchString">A new search string entered by the user; resets to page 1 when provided.</param>
//        /// <param name="pageNumber">The one-based page number to display.</param>
//        public async Task<IActionResult> Index(
//            string currentFilter,
//            string searchString,
//            int? pageNumber)
//        {
//            if (searchString != null)
//            {
//                pageNumber = 1;
//            }
//            else
//            {
//                searchString = currentFilter;
//            }

//            this.ViewData["CurrentFilter"] = searchString;

//            int pageSize = PageSizesConstants.Salons;
//            var pageIndex = pageNumber ?? 1;

//            var salons = await this.salonsService
//                .GetAllWithSortingFilteringAndPagingAsync(
//                    searchString, null, pageSize, pageIndex);
//            var salonsList = salons.ToList();

//            var count = await this.salonsService
//                .GetCountForPaginationAsync(searchString, null);

//            var viewModel = new SalonsPaginatedListViewModel
//            {
//                Salons = new PaginatedList<SalonViewModel>(salonsList, count, pageIndex, pageSize),
//            };

//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Displays the detail page for a specific salon including its available services.
//        /// </summary>
//        /// <param name="id">The salon id.</param>
//        public async Task<IActionResult> Details(string id)
//        {
//            var viewModel = await this.salonsService.GetByIdAsync(id);

//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.View(viewModel);
//        }
//    }
//}
