namespace BeautyBooking.Web.Areas.Administration.Controllers
{
    using BeautyBooking.Common;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.Data.Services;
    using BeautyBooking.Web.ViewModels.Services;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    public class ServicesController : AdministrationController
    {
        private readonly IServicesService servicesService;
        private readonly ISalonsService salonsService;
        private readonly ISalonServicesService salonServicesService;

        public ServicesController(
            IServicesService servicesService,
            ISalonsService salonsService,
            ISalonServicesService salonServicesService,
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
            : base(roleManager, userManager)
        {
            this.servicesService = servicesService;
            this.salonsService = salonsService;
            this.salonServicesService = salonServicesService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new ServicesListViewModel
            {
                Services = await this.servicesService.GetAllAsync(),
            };
            return this.View(viewModel);
        }

        public IActionResult AddService()
        {
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> AddService(ServiceInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            var serviceId = await this.servicesService.AddAsync(input.Name, input.Description);

            // No category — link directly to the one salon if it exists.
            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId != null)
            {
                await this.salonServicesService.AddAsync(new[] { salonId }, serviceId);
            }

            return this.RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteService(int id)
        {
            if (id <= GlobalConstants.SeededDataCounts.Services)
            {
                return this.RedirectToAction("Index");
            }

            await this.servicesService.DeleteAsync(id);

            return this.RedirectToAction("Index");
        }
    }
}
