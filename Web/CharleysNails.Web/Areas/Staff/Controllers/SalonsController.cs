//namespace CharleysNails.Web.Areas.Staff.Controllers
//{
//    using System;
//    using System.IO;
//    using System.Threading.Tasks;

//    using CharleysNails.Data.Common;
//    using CharleysNails.Data.Models;
//    using CharleysNails.Services.Data.Appointments;
//    using CharleysNails.Services.Data.Salons;
//    using CharleysNails.Web.Helpers;
//    using CharleysNails.Web.ViewModels.Salons;
//    using Microsoft.AspNetCore.Hosting;
//    using Microsoft.AspNetCore.Mvc;

//    // Single-salon app: both Administrator and SalonManager are authorized via StaffBaseController.
//    // Resource-level ownership checks are intentionally omitted — per the one-salon-forever
//    // architecture decision there is exactly one salon, reachable by both roles.
//    public class SalonsController : StaffBaseController
//    {
//        private readonly ISalonsService salonsService;
//        private readonly IAppointmentsService appointmentsService;
//        private readonly IWebHostEnvironment webHostEnvironment;

//        public SalonsController(
//            ISalonsService salonsService,
//            IAppointmentsService appointmentsService,
//            IWebHostEnvironment webHostEnvironment)
//        {
//            this.salonsService = salonsService;
//            this.appointmentsService = appointmentsService;
//            this.webHostEnvironment = webHostEnvironment;
//        }

//        public async Task<IActionResult> Details(string id)
//        {
//            var viewModel = await this.salonsService.GetByIdAsync(id);

//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            this.ViewData["Appointments"] = await this.appointmentsService.GetAllBySalonAsync(id);
//            this.ViewData["SalonId"] = id;
//            return this.View(viewModel);
//        }

//        public async Task<IActionResult> Index()
//        {
//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.RedirectToAction("Details", new { id = salonId });
//        }

//        public async Task<IActionResult> Edit()
//        {
//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var viewModel = await this.salonsService.GetByIdForEditAsync(salonId);
//            return this.View(viewModel);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Edit(SalonEditModel input)
//        {
//            if (!this.ModelState.IsValid)
//            {
//                return this.View(input);
//            }

//            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName))
//            {
//                string newImageUrl = null;
//                string oldImageUrl = input.ImageUrl;

//                if (input.Image != null && input.Image.Length > 0)
//                {
//                    if (!ImageFileValidator.IsValidImage(input.Image))
//                    {
//                        this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
//                        return this.View(input);
//                    }

//                    var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
//                    Directory.CreateDirectory(uploadsFolder);
//                    var extension = Path.GetExtension(input.Image.FileName);
//                    var fileName = Guid.NewGuid().ToString("N") + extension;
//                    var filePath = Path.Combine(uploadsFolder, fileName);
//                    using (var stream = new FileStream(filePath, FileMode.Create))
//                    {
//                        await input.Image.CopyToAsync(stream);
//                    }

//                    newImageUrl = "/Images/uploads/" + fileName;
//                }

//                await this.salonsService.UpdateAsync(
//                    input.Id, input.Name, input.City, input.Address, input.Phone, input.ContactEmail, newImageUrl);

//                // Best-effort cleanup: only delete user-uploaded images, never seeded/default ones.
//                if (newImageUrl != null
//                    && oldImageUrl != null
//                    && oldImageUrl.StartsWith("/Images/uploads/"))
//                {
//                    try
//                    {
//                        var oldPhysicalPath = Path.Combine(
//                            this.webHostEnvironment.WebRootPath,
//                            oldImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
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
//            else
//            {
//                // Manager path: load protected fields from DB so form-posted values are ignored.
//                var existing = await this.salonsService.GetByIdForEditAsync(input.Id);
//                await this.salonsService.UpdateAsync(
//                    input.Id, existing.Name, existing.City, existing.Address, input.Phone, input.ContactEmail);
//            }

//            return this.RedirectToAction("Edit");
//        }
//    }
//}
