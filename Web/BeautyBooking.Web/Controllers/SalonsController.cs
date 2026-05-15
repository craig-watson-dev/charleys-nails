namespace BeautyBooking.Web.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Services.Data.Categories;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Web.ViewModels.Categories;
    using BeautyBooking.Web.ViewModels.Common.Pagination;
    using BeautyBooking.Web.ViewModels.Salons;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Handles requests for browsing salons and viewing salon details.
    /// </summary>
    public class SalonsController : BaseController
    {
        private readonly ISalonsService salonsService;
        private readonly ICategoriesService categoriesService;

        /// <summary>
        /// Initializes a new instance of <see cref="SalonsController"/>.
        /// </summary>
        /// <param name="salonsService">Service for retrieving salon data.</param>
        /// <param name="categoriesService">Service for retrieving category data.</param>
        public SalonsController(
            ISalonsService salonsService,
            ICategoriesService categoriesService)
        {
            this.salonsService = salonsService;
            this.categoriesService = categoriesService;
        }

        /// <summary>
        /// Displays a filtered, sorted, and paged list of salons.
        /// </summary>
        /// <param name="sortId">Optional category id to filter salons by category.</param>
        /// <param name="currentFilter">The search string carried over from the previous page request.</param>
        /// <param name="searchString">A new search string entered by the user; resets to page 1 when provided.</param>
        /// <param name="pageNumber">The one-based page number to display.</param>
        public async Task<IActionResult> Index(
            int? sortId, // categoryId
            string currentFilter,
            string searchString,
            int? pageNumber)
        {
            if (sortId != null)
            {
                var category = await this.categoriesService
                    .GetByIdAsync<CategorySimpleViewModel>(sortId.Value);
                if (category == null)
                {
                    return new StatusCodeResult(404);
                }

                this.ViewData["CategoryName"] = category.Name;
            }

            this.ViewData["CurrentSort"] = sortId;

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            this.ViewData["CurrentFilter"] = searchString;

            int pageSize = PageSizesConstants.Salons;
            var pageIndex = pageNumber ?? 1;

            var salons = await this.salonsService
                .GetAllWithSortingFilteringAndPagingAsync<SalonViewModel>(
                    searchString, sortId, pageSize, pageIndex);
            var salonsList = salons.ToList();

            var count = await this.salonsService
                .GetCountForPaginationAsync(searchString, sortId);

            var viewModel = new SalonsPaginatedListViewModel
            {
                Salons = new PaginatedList<SalonViewModel>(salonsList, count, pageIndex, pageSize),
            };

            return this.View(viewModel);
        }

        /// <summary>
        /// Displays the detail page for a specific salon including its available services.
        /// </summary>
        /// <param name="id">The salon id.</param>
        public async Task<IActionResult> Details(string id)
        {
            var viewModel = await this.salonsService.GetByIdAsync<SalonWithServicesViewModel>(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }
    }
}
