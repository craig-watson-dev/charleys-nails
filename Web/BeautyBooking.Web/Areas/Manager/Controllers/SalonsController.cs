namespace BeautyBooking.Web.Areas.Manager.Controllers
{
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    public class SalonsController : ManagerBaseController
    {
        private readonly ISalonsService salonsService;
        private readonly ISalonServicesService salonServicesService;
        private readonly IAppointmentsService appointmentsService;
        private readonly UserManager<ApplicationUser> userManager;

        public SalonsController(
            ISalonsService salonsService,
            ISalonServicesService salonServicesService,
            IAppointmentsService appointmentsService,
            UserManager<ApplicationUser> userManager)
        {
            this.salonsService = salonsService;
            this.salonServicesService = salonServicesService;
            this.appointmentsService = appointmentsService;
            this.userManager = userManager;
        }

        public async Task<IActionResult> Details(string id)
        {
            var viewModel = await this.salonsService.GetByIdAsync(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            this.ViewData["Appointments"] = await this.appointmentsService.GetAllBySalonAsync(id);
            this.ViewData["SalonId"] = id;
            return this.View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeServiceAvailableStatus(string salonId, int serviceId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.salonServicesService.ChangeAvailableStatusAsync(salonId, serviceId);

            return this.RedirectToAction("Details", new { id = salonId });
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmAppointment(string id, string salonId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.appointmentsService.ConfirmAsync(id);
            return this.RedirectToAction("Details", new { id = salonId });
        }

        [HttpPost]
        public async Task<IActionResult> DeclineAppointment(string id, string salonId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.appointmentsService.DeclineAsync(id);
            return this.RedirectToAction("Details", new { id = salonId });
        }
    }
}
