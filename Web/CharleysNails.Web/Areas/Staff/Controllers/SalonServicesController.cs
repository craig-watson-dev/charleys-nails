//// CharleysNails.Web.Areas.Staff.Controllers.SalonServicesController.cs//
//namespace CharleysNails.Web.Areas.Staff.Controllers
//{
//    using System;
//    using System.IO;
//    using System.Threading.Tasks;

//    using CharleysNails.Data.Common;
//    using CharleysNails.Services.Data.Salons;
//    using CharleysNails.Services.Data.Services;
//    using CharleysNails.Web.Helpers;
//    using CharleysNails.Web.ViewModels.SalonServices;
//    using Microsoft.AspNetCore.Authorization;
//    using Microsoft.AspNetCore.Hosting;
//    using Microsoft.AspNetCore.Mvc;

//    /// <summary>
//    /// Staff-area controller for managing the salon's service catalogue.
//    /// Handles service listing, availability toggling, service creation,
//    /// service editing, image upload and image replacement.
//    /// </summary>
//    public class SalonServicesController : StaffBaseController
//    {
//        private readonly ISalonsService salonsService;
//        private readonly IServicesService servicesService;
//        private readonly ISalonServicesService salonServicesService;
//        private readonly IWebHostEnvironment webHostEnvironment;

//        public SalonServicesController(
//            ISalonsService salonsService,
//            IServicesService servicesService,
//            ISalonServicesService salonServicesService,
//            IWebHostEnvironment webHostEnvironment)
//        {
//            this.salonsService = salonsService;
//            this.servicesService = servicesService;
//            this.salonServicesService = salonServicesService;
//            this.webHostEnvironment = webHostEnvironment;
//        }

//        /// <summary>
//        /// Displays the staff service-management page for the single configured salon.
//        /// </summary>
//        public async Task<IActionResult> Index()
//        {
//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var viewModel = await this.salonsService.GetByIdAsync(salonId);
//            this.ViewData["SalonId"] = salonId;
//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Toggles whether a service is available for booking.
//        /// Called asynchronously from the staff services page.
//        /// </summary>
//        [HttpPost]
//        public async Task<IActionResult> ToggleService(string salonId, int serviceId)
//        {
//            await this.salonServicesService.ChangeAvailableStatusAsync(salonId, serviceId);
//            return this.Json(new { success = true });
//        }

//        /// <summary>
//        /// Displays the add-service form.
//        /// Restricted to administrators.
//        /// </summary>
//        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
//        public IActionResult AddService()
//        {
//            return this.View();
//        }

//        /// <summary>
//        /// Creates a new service, saves its uploaded image, links it to the salon,
//        /// and stores the salon-specific duration and price.
//        /// </summary>
//        [HttpPost]
//        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
//        public async Task<IActionResult> AddService(SalonServiceInputModel input)
//        {
//            if (!this.ModelState.IsValid)
//            {
//                return this.View(input);
//            }

//            var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
//            Directory.CreateDirectory(uploadsFolder);
//            var extension = Path.GetExtension(input.Image.FileName);
//            var fileName = Guid.NewGuid().ToString("N") + extension;
//            var filePath = Path.Combine(uploadsFolder, fileName);
//            using (var stream = new FileStream(filePath, FileMode.Create))
//            {
//                await input.Image.CopyToAsync(stream);
//            }

//            var imageUrl = "/Images/uploads/" + fileName;

//            var serviceId = await this.servicesService.AddAsync(input.Name, input.Description, input.DurationMinutes.Value, imageUrl);

//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId != null)
//            {
//                await this.salonServicesService.AddAsync(new[] { salonId }, serviceId);
//                await this.salonServicesService.UpdatePriceAsync(salonId, serviceId, input.Price.Value);
//            }

//            this.SetSuccessMessage("Service added successfully.");
//            return this.RedirectToAction("Index");
//        }

//        /// <summary>
//        /// Displays the edit-service form for an existing salon service.
//        /// </summary>
//        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
//        public async Task<IActionResult> EditService(int id)
//        {
//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var viewModel = await this.servicesService.GetForEditAsync(salonId, id);
//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Updates service details, salon-specific price, and optionally replaces the image.
//        /// Existing images are preserved when no new image is uploaded.
//        /// </summary>
//        [HttpPost]
//        [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
//        public async Task<IActionResult> EditService(int id, SalonServiceInputModel input)
//        {
//            // Image is optional on edit (existing image is preserved when no new file is uploaded),
//            // so drop the RequiredFile error the shared BaseInputModel attribute produces.
//            this.ModelState.Remove(nameof(input.Image));

//            if (!this.ModelState.IsValid)
//            {
//                return this.View(input);
//            }

//            await this.servicesService.UpdateAsync(id, input.Name, input.Description, input.DurationMinutes.Value);

//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId != null)
//            {
//                await this.salonServicesService.UpdatePriceAsync(salonId, id, input.Price.Value);
//            }

//            if (input.Image != null && input.Image.Length > 0)
//            {
//                if (!ImageFileValidator.IsValidImage(input.Image))
//                {
//                    this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
//                    return this.View(input);
//                }

//                var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
//                Directory.CreateDirectory(uploadsFolder);
//                var extension = Path.GetExtension(input.Image.FileName);
//                var fileName = Guid.NewGuid().ToString("N") + extension;
//                var filePath = Path.Combine(uploadsFolder, fileName);
//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await input.Image.CopyToAsync(stream);
//                }

//                var newImageUrl = "/Images/uploads/" + fileName;
//                await this.servicesService.UpdateImageAsync(id, newImageUrl);

//                // Best-effort cleanup: only delete user-uploaded images, never seeded/default ones.
//                if (input.ImageUrl != null && input.ImageUrl.StartsWith("/Images/uploads/"))
//                {
//                    try
//                    {
//                        var oldPhysicalPath = Path.Combine(
//                            this.webHostEnvironment.WebRootPath,
//                            input.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
//                        if (System.IO.File.Exists(oldPhysicalPath))
//                        {
//                            System.IO.File.Delete(oldPhysicalPath);
//                        }
//                    }
//                    catch
//                    {
//                        // File cleanup is best-effort; do not surface to user.
//                    }
//                }
//            }

//            this.SetSuccessMessage("Service updated successfully.");
//            return this.RedirectToAction("Index");
//        }
//    }
//}
