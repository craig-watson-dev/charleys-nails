// Web/CharleysNails.Web.Infrastructure/ViewComponents/SalonsSimpleListViewComponent.cs //

namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Web.ViewModels.Salons;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// View component that displays a lightweight list of salons
    /// for salon manager navigation and selection menus.
    /// </summary>
    public class SalonsSimpleListViewComponent : ViewComponent
    {
        private readonly ISalonsService salonsService;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="SalonsSimpleListViewComponent"/> class.
        /// </summary>
        /// <param name="salonsService">
        /// The salons service.
        /// </param>
        public SalonsSimpleListViewComponent(
            ISalonsService salonsService)
        {
            this.salonsService = salonsService;
        }

        /// <summary>
        /// Builds the salons selection list view component.
        /// </summary>
        /// <returns>
        /// A rendered salons selection list view component.
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            /*
             * Currently used as a navigation menu within the salon manager area.
             *
             * At present, administrators can manage all salons.
             * If salon ownership is introduced later,
             * filtering by owner should be added here.
             */

            var salons = await this.salonsService
                .GetAllSimpleAsync();

            var viewModel = new SalonsSimpleListViewModel
            {
                Salons = salons.ToList(),
            };

            return this.View(viewModel);
        }
    }
}
