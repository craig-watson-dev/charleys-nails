namespace BeautyBooking.Web.Areas.Administration.Controllers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Web.Helpers;
    using BeautyBooking.Services.Data.Cities;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.Data.Services;
    using BeautyBooking.Web.ViewModels.Salons;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;

    public class SalonsController : AdministrationController
    {
        private readonly ISalonsService salonsService;
        private readonly ICitiesService citiesService;
        private readonly IServicesService servicesService;
        private readonly ISalonServicesService salonServicesService;
        private readonly IWebHostEnvironment webHostEnvironment;

        public SalonsController(
            ISalonsService salonsService,
            ICitiesService citiesService,
            IServicesService servicesService,
            ISalonServicesService salonServicesService,
            IWebHostEnvironment webHostEnvironment)
        {
            this.salonsService = salonsService;
            this.citiesService = citiesService;
            this.servicesService = servicesService;
            this.salonServicesService = salonServicesService;
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new SalonsListViewModel
            {
                Salons = await this.salonsService.GetAllAsync(),
            };
            return this.View(viewModel);
        }

        public async Task<IActionResult> AddSalon()
        {
            var cities = await this.citiesService.GetAllForSelectAsync();
            this.ViewData["Cities"] = new SelectList(cities, "Id", "Name");
            return this.View();
        }

        [HttpPost]
        public async Task<IActionResult> AddSalon(SalonInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            if (input.Image != null && input.Image.Length > 0 && !ImageFileValidator.IsValidImage(input.Image))
            {
                this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
                return this.View(input);
            }

            if (!await this.citiesService.ExistsAsync(input.CityId))
            {
                var cities = await this.citiesService.GetAllForSelectAsync();
                this.ViewData["Cities"] = new SelectList(cities, "Id", "Name");
                this.ModelState.AddModelError(nameof(input.CityId), "Selected city does not exist.");
                return this.View(input);
            }

            string imageUrl = GlobalConstants.Images.Nails4;
            if (input.Image != null && input.Image.Length > 0)
            {
                var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var extension = Path.GetExtension(input.Image.FileName);
                var fileName = Guid.NewGuid().ToString("N") + extension;
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await input.Image.CopyToAsync(stream);
                }

                imageUrl = "/Images/uploads/" + fileName;
            }

            var salonId = await this.salonsService.AddAsync(input.Name, input.CityId, input.Address, imageUrl, input.Phone, input.ContactEmail);

            // No category — link the new salon to all existing services.
            var servicesIds = await this.servicesService.GetAllIdsAsync();
            await this.salonServicesService.AddAsync(salonId, servicesIds);

            return this.RedirectToAction("Index");
        }

        public async Task<IActionResult> EditSalon(string id)
        {
            var viewModel = await this.salonsService.GetByIdForEditAsync(id);
            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            var cities = await this.citiesService.GetAllForSelectAsync();
            this.ViewData["Cities"] = new SelectList(cities, "Id", "Name", viewModel.CityId);
            return this.View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditSalon(BeautyBooking.Web.ViewModels.Salons.SalonEditModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            await this.salonsService.UpdateAsync(input.Id, input.Name, input.CityId, input.Address, input.Phone, input.ContactEmail);
            return this.RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSalon(string id)
        {
            if (id.StartsWith(GlobalConstants.SeededDataCounts.SeededSalonIdPrefix))
            {
                return this.RedirectToAction("Index");
            }

            await this.salonsService.DeleteAsync(id);

            return this.RedirectToAction("Index");
        }
    }
}
