namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.SalonServicesServices;
    using Microsoft.AspNetCore.Mvc;

    public class SalonServiceDetailsViewComponent : ViewComponent
    {
        private readonly ISalonServicesService salonServicesService;

        public SalonServiceDetailsViewComponent(ISalonServicesService salonServicesService)
        {
            this.salonServicesService = salonServicesService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string salonId, int serviceId)
        {
            var viewModel =
                await this.salonServicesService.GetByIdAsDetailsAsync(salonId, serviceId);

            return this.View(viewModel);
        }
    }
}
