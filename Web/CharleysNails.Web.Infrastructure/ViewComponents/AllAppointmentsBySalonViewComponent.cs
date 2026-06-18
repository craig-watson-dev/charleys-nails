namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Mvc;

    public class AllAppointmentsBySalonViewComponent : ViewComponent
    {
        private readonly IAppointmentsService appointmentsService;

        public AllAppointmentsBySalonViewComponent(IAppointmentsService appointmentsService)
        {
            this.appointmentsService = appointmentsService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string salonId)
        {
            var viewModel = new AppointmentsListViewModel
            {
                Appointments =
                    (await this.appointmentsService.GetAllBySalonAsync(salonId)).ToList(),
            };

            return this.View(viewModel);
        }
    }
}
