namespace BeautyBooking.Web.Areas.Staff.Controllers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.Data.Services;
    using BeautyBooking.Web.Helpers;
    using BeautyBooking.Web.ViewModels.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;

    public class ServicesController : StaffBaseController
    {
        private readonly ISalonsService salonsService;
        private readonly IServicesService servicesService;
        private readonly ISalonServicesService salonServicesService;
        private readonly IWebHostEnvironment webHostEnvironment;

        public ServicesController(
            ISalonsService salonsService,
            IServicesService servicesService,
            ISalonServicesService salonServicesService,
            IWebHostEnvironment webHostEnvironment)
        {
            this.salonsService = salonsService;
            this.servicesService = servicesService;
            this.salonServicesService = salonServicesService;
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId == null)
            {
                return new StatusCodeResult(404);
            }

            var viewModel = await this.salonsService.GetByIdAsync(salonId);
            this.ViewData["SalonId"] = salonId;
            return this.View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleService(string salonId, int serviceId)
        {
            await this.salonServicesService.ChangeAvailableStatusAsync(salonId, serviceId);
            return this.Json(new { success = true });
        }

        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
        public IActionResult AddService()
        {
            return this.View();
        }

        [HttpPost]
        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
        public async Task<IActionResult> AddService(ServiceInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            string imageUrl = null;
            if (input.Image != null && input.Image.Length > 0)
            {
                if (!ImageFileValidator.IsValidImage(input.Image))
                {
                    this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
                    return this.View(input);
                }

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

            var serviceId = await this.servicesService.AddAsync(input.Name, input.Description, input.DurationMinutes, imageUrl);

            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId != null)
            {
                await this.salonServicesService.AddAsync(new[] { salonId }, serviceId);
                await this.salonServicesService.UpdatePriceAsync(salonId, serviceId, input.Price);
            }

            this.SetSuccessMessage("Service added successfully.");
            return this.RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
        public async Task<IActionResult> DeleteService(int id)
        {
            if (id <= GlobalConstants.SeededDataCounts.Services)
            {
                return this.RedirectToAction("Index");
            }

            await this.servicesService.DeleteAsync(id);

            return this.RedirectToAction("Index");
        }

        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
        public async Task<IActionResult> EditService(int id)
        {
            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId == null)
            {
                return new StatusCodeResult(404);
            }

            var viewModel = await this.servicesService.GetForEditAsync(salonId, id);
            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
        public async Task<IActionResult> EditService(int id, ServiceEditModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            await this.servicesService.UpdateAsync(id, input.Name, input.Description, input.DurationMinutes);

            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId != null)
            {
                await this.salonServicesService.UpdatePriceAsync(salonId, id, input.Price);
            }

            if (input.Image != null && input.Image.Length > 0)
            {
                if (!ImageFileValidator.IsValidImage(input.Image))
                {
                    this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
                    return this.View(input);
                }

                var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var extension = Path.GetExtension(input.Image.FileName);
                var fileName = Guid.NewGuid().ToString("N") + extension;
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await input.Image.CopyToAsync(stream);
                }

                var newImageUrl = "/Images/uploads/" + fileName;
                await this.servicesService.UpdateImageAsync(id, newImageUrl);

                // Best-effort cleanup: only delete user-uploaded images, never seeded/default ones.
                if (input.ImageUrl != null && input.ImageUrl.StartsWith("/Images/uploads/"))
                {
                    try
                    {
                        var oldPhysicalPath = Path.Combine(
                            this.webHostEnvironment.WebRootPath,
                            input.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(oldPhysicalPath))
                        {
                            System.IO.File.Delete(oldPhysicalPath);
                        }
                    }
                    catch
                    {
                        // File cleanup is best-effort; do not surface to user.
                    }
                }
            }

            this.SetSuccessMessage("Service updated successfully.");
            return this.RedirectToAction("Index");
        }
    }
}
