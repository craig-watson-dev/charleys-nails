namespace CharleysNails.Web.Areas.Staff.Controllers
{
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

                    newImageUrl = await UploadedImageStore.SaveAsync(
                        this.webHostEnvironment.WebRootPath, input.Image);
                }

                await this.salonsService.UpdateAsync(
                    input.Id, input.Name, input.City, input.Address, input.Phone, input.ContactEmail, newImageUrl);

                // oldImageUrl is a posted field; TryDelete only removes files inside the uploads folder.
                if (newImageUrl != null)
                {
                    UploadedImageStore.TryDelete(this.webHostEnvironment.WebRootPath, oldImageUrl);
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
