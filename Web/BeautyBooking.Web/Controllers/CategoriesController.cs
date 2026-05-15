namespace BeautyBooking.Web.Controllers
{
    using System.Threading.Tasks;

    using BeautyBooking.Services.Data.Categories;
    using BeautyBooking.Web.ViewModels.Categories;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Handles requests for browsing nail service categories.
    /// </summary>
    public class CategoriesController : BaseController
    {
        private readonly ICategoriesService categoriesService;

        /// <summary>
        /// Initializes a new instance of <see cref="CategoriesController"/>.
        /// </summary>
        /// <param name="categoriesService">Service for retrieving category data.</param>
        public CategoriesController(ICategoriesService categoriesService)
        {
            this.categoriesService = categoriesService;
        }

        /// <summary>
        /// Displays all service categories.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var viewModel = new CategoriesListViewModel
            {
                Categories = await this.categoriesService.GetAllAsync<CategoryViewModel>(),
            };
            return this.View(viewModel);
        }
    }
}
