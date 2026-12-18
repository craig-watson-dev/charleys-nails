// Web/CharleysNails.Web/Areas/Staff/Controllers/SalonServicesController.cs
namespace CharleysNails.Web.Areas.Staff.Controllers;

using System;
using System.IO;
using System.Threading.Tasks;

using CharleysNails.Data.Common;
using CharleysNails.Services.Data.Services;
using CharleysNails.Web.Helpers;
using CharleysNails.Web.ViewModels.SalonServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Staff-area controller for managing the salon's service catalogue.
/// Handles service listing, availability toggling, service creation,
/// service editing, image upload and image replacement.
/// </summary>
public class SalonServicesController : StaffBaseController
{
    private readonly IServicesService servicesService;
    private readonly IWebHostEnvironment webHostEnvironment;

    /// <summary>
    /// Initializes a new instance of the <see cref="SalonServicesController"/> class.
    /// </summary>
    /// <param name="servicesService">
    /// The service catalogue data operations.
    /// </param>
    /// <param name="webHostEnvironment">
    /// The hosting environment, used to resolve the web root for image uploads.
    /// </param>
    public SalonServicesController(
        IServicesService servicesService,
        IWebHostEnvironment webHostEnvironment)
    {
        this.servicesService = servicesService;
        this.webHostEnvironment = webHostEnvironment;
    }

    /// <summary>
    /// Displays the staff service-management grid, including unavailable services.
    /// </summary>
    /// <returns>
    /// The view rendered with all services for staff management.
    /// </returns>
    public async Task<IActionResult> Index()
    {
        var services = await this.servicesService.GetAllForStaffAsync();

        return this.View(services);
    }

    /// <summary>
    /// Toggles whether a service is available for booking.
    /// Called asynchronously from the staff services page.
    /// </summary>
    /// <param name="serviceId">
    /// The id of the service whose availability is to be toggled.
    /// </param>
    /// <returns>
    /// A JSON result indicating the toggle succeeded.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> ToggleService(int serviceId)
    {
        try
        {
            await this.servicesService.ChangeAvailabilityAsync(serviceId);
        }
        catch (InvalidOperationException)
        {
            // The service no longer exists (for example, deleted in another tab).
            return this.NotFound(new { success = false });
        }

        return this.Json(new { success = true });
    }

    /// <summary>
    /// Displays the add-service form. Restricted to administrators.
    /// </summary>
    /// <returns>
    /// The empty add-service form view.
    /// </returns>
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public IActionResult AddService()
    {
        return this.View();
    }

    /// <summary>
    /// Creates a new service and saves its uploaded image. Restricted to administrators.
    /// </summary>
    /// <param name="input">
    /// The submitted service details and uploaded image.
    /// </param>
    /// <returns>
    /// A redirect to the index on success, or the form view with validation errors.
    /// </returns>
    [HttpPost]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> AddService(SalonServiceInputModel input)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(input);
        }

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

        var imageUrl = UploadedImagePath.UrlPrefix + fileName;

        await this.servicesService.AddAsync(
            input.Name,
            input.Description,
            input.Price.Value,
            input.DurationMinutes.Value,
            imageUrl);

        this.SetSuccessMessage("Service added and available for booking.");
        return this.RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the edit-service form for an existing service. Restricted to administrators.
    /// </summary>
    /// <param name="id">
    /// The id of the service to edit.
    /// </param>
    /// <returns>
    /// The edit-service form view, or a 404 if the service was not found.
    /// </returns>
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> EditService(int id)
    {
        var viewModel = await this.servicesService.GetForEditAsync(id);
        if (viewModel == null)
        {
            return new StatusCodeResult(404);
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Updates service details and optionally replaces the image. Restricted to administrators.
    /// Existing images are preserved when no new image is uploaded.
    /// </summary>
    /// <param name="id">
    /// The id of the service to update.
    /// </param>
    /// <param name="input">
    /// The submitted service details and optional replacement image.
    /// </param>
    /// <returns>
    /// A redirect to the index on success, or the form view with validation errors.
    /// </returns>
    [HttpPost]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> EditService(int id, SalonServiceInputModel input)
    {
        // Image is optional on edit (existing image is preserved when no new file is uploaded),
        // so drop the RequiredFile error the shared BaseInputModel attribute produces.
        this.ModelState.Remove(nameof(input.Image));

        if (!this.ModelState.IsValid)
        {
            return this.View(input);
        }

        // Check the replacement image before saving anything, so a rejected image
        // does not leave the text fields half-updated.
        var hasNewImage = input.Image != null && input.Image.Length > 0;
        if (hasNewImage && !ImageFileValidator.IsValidImage(input.Image))
        {
            this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
            return this.View(input);
        }

        await this.servicesService.UpdateAsync(
            id,
            input.Name,
            input.Description,
            input.Price.Value,
            input.DurationMinutes.Value);

        if (hasNewImage)
        {
            var uploadsFolder = UploadedImagePath.GetUploadsFolder(this.webHostEnvironment.WebRootPath);
            Directory.CreateDirectory(uploadsFolder);
            var extension = Path.GetExtension(input.Image.FileName);
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await input.Image.CopyToAsync(stream);
            }

            var newImageUrl = UploadedImagePath.UrlPrefix + fileName;
            await this.servicesService.UpdateImageAsync(id, newImageUrl);

            // Best-effort cleanup: only delete user-uploaded images, never seeded/default ones.
            // ImageUrl is a posted field, so it must resolve to a file inside the uploads folder.
            if (UploadedImagePath.TryResolve(this.webHostEnvironment.WebRootPath, input.ImageUrl, out var oldPhysicalPath))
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

        this.SetSuccessMessage("Service updated successfully.");
        return this.RedirectToAction("Index");
    }
}
