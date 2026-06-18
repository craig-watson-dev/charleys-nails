namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Web.ViewModels.Salons;
    using Microsoft.AspNetCore.Mvc;

    public class SalonsSimpleListViewComponent : ViewComponent
    {
        private readonly ISalonsService salonsService;

        public SalonsSimpleListViewComponent(ISalonsService salonsService)
        {
            this.salonsService = salonsService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // This is used as a Menu in Salon Manager Area
            // Now only the Admin can Add Salons and only the seeded Manager can manage all of them
            // When Registering a Salon becomes an option for every user, UserId (OwnerId for Salons) would be checked here
            var viewModel = new SalonsSimpleListViewModel
            {
                Salons = await this.salonsService.GetAllSimpleAsync(),
            };

            return this.View(viewModel);
        }
    }
}
