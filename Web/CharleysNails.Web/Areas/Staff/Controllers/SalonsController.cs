namespace CharleysNails.Web.Areas.Staff.Controllers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Web.Helpers;
    using CharleysNails.Web.ViewModels.Salons;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc;

    // Single-salon app: both Administrator and SalonManager are authorized via StaffBaseController.
    // Resource-level ownership checks are intentionally omitted — per the one-salon-forever
    // architecture decision there is exactly one salon, reachable by both roles.
    public class SalonsController : StaffBaseController
    {
        private readonly ISalonsService salonsService;
        private readonly IWebHostEnvironment webHostEnvironment;

        public SalonsController(
            ISalonsService salonsService,
            IWebHostEnvironment webHostEnvironment)
        {
            this.salonsService = salonsService;
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Edit()
        {
            var salonId = await this.salonsService.GetSingleIdAsync();
            if (salonId == null)
            {
                return new StatusCodeResult(404);
            }

            var viewModel = await this.salonsService.GetByIdForEditAsync(salonId.Value);
            return this.View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SalonEditModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(input);
            }

            // Id is a posted field; an unknown one is a 404, not an unhandled exception.
            var existing = await this.salonsService.GetByIdForEditAsync(input.Id);
            if (existing == null)
            {
                return this.NotFound();
            }

            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName))
            {
                string? newImageUrl = null;
                string oldImageUrl = input.ImageUrl;

                if (input.Image != null && input.Image.Length > 0)
                {
                    if (!ImageFileValidator.IsValidImage(input.Image))
                    {
                        this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
                        return this.View(input);
                    }

                    var uploadsFolder = UploadedImagePath.GetUploadsFolder(this.webHostEnvironment.WebRootPath);
                    Directory.CreateDirectory(uploadsFolder);
                    var extension = Path.GetExtension(input.Image.FileName);
                    var fileName = Guid.NewGuid().ToString("N") + extension;
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await input.Image.CopyToAsync(stream);
                    }

                    newImageUrl = UploadedImagePath.UrlPrefix + fileName;
                }

                await this.salonsService.UpdateAsync(
                    input.Id, input.Name, input.City, input.Address, input.Phone, input.ContactEmail, newImageUrl);

                // Best-effort cleanup: only delete user-uploaded images, never seeded/default ones.
                // oldImageUrl is a posted field, so it must resolve to a file inside the uploads folder.
                if (newImageUrl != null
                    && UploadedImagePath.TryResolve(this.webHostEnvironment.WebRootPath, oldImageUrl, out var oldPhysicalPath))
                {
                    try
                    {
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
            else
            {
                // Manager path: protected fields come from the DB so form-posted values are ignored.
                await this.salonsService.UpdateAsync(
                    input.Id, existing.Name, existing.City, existing.Address, input.Phone, input.ContactEmail);
            }

            return this.RedirectToAction("Edit");
        }
    }
}
