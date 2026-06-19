// Web/CharleysNails.Web.Infrastructure/ViewComponents/AllAppointmentsBySalonViewComponent.cs //

namespace CharleysNails.Web.Infrastructure.ViewComponents
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Displays all appointment records for staff appointment views.
    /// </summary>
    public class AllAppointmentsBySalonViewComponent : ViewComponent
    {
        private readonly IAppointmentsService appointmentsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllAppointmentsBySalonViewComponent"/> class.
        /// </summary>
        /// <param name="appointmentsService">The appointments service.</param>
        public AllAppointmentsBySalonViewComponent(
            IAppointmentsService appointmentsService)
        {
            this.appointmentsService = appointmentsService;
        }

        /// <summary>
        /// Builds the appointment list view component.
        /// </summary>
        /// <returns>A rendered appointment list view component.</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var appointments = await this.appointmentsService.GetAllAsync();

            var viewModel = new AppointmentsListViewModel
            {
                Appointments = appointments.ToList(),
            };

            return this.View(viewModel);
        }
    }
}