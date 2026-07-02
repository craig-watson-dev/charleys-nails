// Web/CharleysNails.Web/Areas/Staff/Controllers/BlogsController.cs
namespace CharleysNails.Web.Areas.Staff.Controllers;

using System;
using System.IO;
using System.Threading.Tasks;

using CharleysNails.Data.Common;
using CharleysNails.Data.Models;
using CharleysNails.Services.Data.BlogPosts;
using CharleysNails.Web.Helpers;
using CharleysNails.Web.ViewModels.BlogPosts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Staff-area controller for managing blog posts.
/// </summary>
public class BlogsController : StaffBaseController
{
    private readonly IBlogPostsService blogPostsService;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IWebHostEnvironment webHostEnvironment;

    /// <summary>
    /// Initializes a new instance of the <see cref="BlogsController"/> class.
    /// </summary>
    public BlogsController(
        IBlogPostsService blogPostsService,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment webHostEnvironment)
    {
        this.blogPostsService = blogPostsService;
        this.userManager = userManager;
        this.webHostEnvironment = webHostEnvironment;
    }

    /// <summary>
    /// Displays all active and removed blog posts for staff management.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var blogs = await this.blogPostsService.GetAllForStaffAsync();

        return this.View(blogs);
    }

    /// <summary>
    /// Toggles whether a blog post is visible publicly.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ToggleBlog(int blogId)
    {
        await this.blogPostsService.ChangeAvailabilityAsync(blogId);

        return this.Json(new { success = true });
    }

    /// <summary>
    /// Displays the add-blog form. Restricted to administrators.
    /// </summary>
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public IActionResult AddBlog()
    {
        return this.View();
    }

    /// <summary>
    /// Creates a new blog post. Restricted to administrators.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> AddBlog(BlogPostInputModel input)
    {
        this.ModelState.Remove(nameof(input.Author));

        if (!this.ModelState.IsValid)
        {
            return this.View(input);
        }

        if (!ImageFileValidator.IsValidImage(input.Image!))
        {
            this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
            return this.View(input);
        }

        var imageUrl = await this.SaveImageAsync(input);
        var authorId = this.userManager.GetUserId(this.User) ?? string.Empty;

        await this.blogPostsService.AddAsync(
            input.Title,
            input.Content,
            authorId,
            imageUrl);

        this.SetSuccessMessage("Blog added successfully.");
        return this.RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the edit-blog form. Restricted to administrators.
    /// </summary>
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> EditBlog(int id)
    {
        var viewModel = await this.blogPostsService.GetForEditAsync(id);
        if (viewModel == null)
        {
            return new StatusCodeResult(404);
        }

        return this.View(viewModel);
    }

    /// <summary>
    /// Updates an existing blog post. Restricted to administrators.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    public async Task<IActionResult> EditBlog(int id, BlogPostInputModel input)
    {
        this.ModelState.Remove(nameof(input.Author));
        this.ModelState.Remove(nameof(input.Image));

        if (!this.ModelState.IsValid)
        {
            return this.View(input);
        }

        await this.blogPostsService.UpdateAsync(id, input.Title, input.Content);

        if (input.Image != null && input.Image.Length > 0)
        {
            if (!ImageFileValidator.IsValidImage(input.Image))
            {
                this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
                return this.View(input);
            }

            var newImageUrl = await this.SaveImageAsync(input);
            await this.blogPostsService.UpdateImageAsync(id, newImageUrl);
            this.TryDeleteUploadedImage(input.ImageUrl);
        }

        this.SetSuccessMessage("Blog updated successfully.");
        return this.RedirectToAction("Index");
    }

    private async Task<string> SaveImageAsync(BlogPostInputModel input)
    {
        var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(input.Image!.FileName);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await input.Image.CopyToAsync(stream);
        }

        return "/Images/Uploads/" + fileName;
    }

    private void TryDeleteUploadedImage(string? imageUrl)
    {
        if (imageUrl == null || !imageUrl.StartsWith("/Images/Uploads/"))
        {
            return;
        }

        try
        {
            var oldPhysicalPath = Path.Combine(
                this.webHostEnvironment.WebRootPath,
                imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(oldPhysicalPath))
            {
                System.IO.File.Delete(oldPhysicalPath);
            }
        }
        catch
        {
            // Image cleanup is best-effort; do not block the edit flow.
        }
    }
}
