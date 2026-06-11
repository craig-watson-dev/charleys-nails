namespace BeautyBooking.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using BeautyBooking.Services.Data.Appointments;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    public class DashboardController : AdministrationController
    {
        private readonly IAppointmentsService appointmentsService;

        public DashboardController(
            IAppointmentsService appointmentsService,
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
            : base(roleManager, userManager)
        {
            this.appointmentsService = appointmentsService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = await this.appointmentsService.GetDashboardDataAsync();
            return this.View(viewModel);
        }
    }
}