namespace BeautyBooking.Web.Areas.Manager.Controllers
{
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using Microsoft.AspNetCore.Identity;
    using BeautyBooking.Web.ViewModels.Salons;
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

        public async Task<IActionResult> Index()
        {
            var userId = this.userManager.GetUserId(this.User);
            var salons = await this.salonsService.GetAllByUserAsync(userId);
            if (salons.Count() == 1)
            {
                return this.RedirectToAction("Details", new { id = salons.First().Id });
            }
            return this.View(salons);
        }

        public async Task<IActionResult> Services()
        {
            var userId = this.userManager.GetUserId(this.User);
            var salons = await this.salonsService.GetAllByUserAsync(userId);
            var salon = salons.FirstOrDefault();
            if (salon == null) return new StatusCodeResult(404);
            if (salons.Count() > 1)
                return this.RedirectToAction("Index");
            var viewModel = await this.salonsService.GetByIdAsync(salon.Id);
            this.ViewData["SalonId"] = salon.Id;
            return this.View(viewModel);
        }

        public async Task<IActionResult> Appointments()
        {
            var userId = this.userManager.GetUserId(this.User);
            var salons = await this.salonsService.GetAllByUserAsync(userId);
            var salon = salons.FirstOrDefault();
            if (salon == null) return new StatusCodeResult(404);
            if (salons.Count() > 1)
                return this.RedirectToAction("Index");
            this.ViewData["Appointments"] = await this.appointmentsService.GetAllBySalonAsync(salon.Id);
            this.ViewData["SalonId"] = salon.Id;
            return this.View();
        }

        public async Task<IActionResult> Edit()
        {
            var userId = this.userManager.GetUserId(this.User);
            var salons = await this.salonsService.GetAllByUserAsync(userId);
            var salon = salons.FirstOrDefault();
            if (salon == null) return new StatusCodeResult(404);
            if (salons.Count() > 1)
                return this.RedirectToAction("Index");
            var viewModel = await this.salonsService.GetByIdForEditAsync(salon.Id);
            return this.View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SalonEditModel input)
        {
            var userId = this.userManager.GetUserId(this.User);
            if (!await this.salonsService.IsOwnedByAsync(input.Id, userId))
            {
                return this.Forbid();
            }

            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            await this.salonsService.UpdateAsync(input.Id, input.Name, input.City, input.Address, input.Phone, input.ContactEmail);
            return this.RedirectToAction("Edit");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleService(string salonId, int serviceId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.salonServicesService.ChangeAvailableStatusAsync(salonId, serviceId);

            return this.Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> ChangeServiceAvailableStatus(string salonId, int serviceId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.salonServicesService.ChangeAvailableStatusAsync(salonId, serviceId);

            return this.Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmAppointment(string id, string salonId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.appointmentsService.ConfirmAsync(id);
            return this.Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeclineAppointment(string id, string salonId)
        {
            if (!await this.salonsService.IsOwnedByAsync(salonId, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            await this.appointmentsService.DeclineAsync(id);
            return this.Json(new { success = true });
        }
    }
}
