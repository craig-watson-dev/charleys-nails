// Web/CharleysNails.Web/Areas/Staff/Controllers/BlogsController.cs
namespace CharleysNails.Web.Areas.Staff.Controllers;

using System;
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
        try
        {
            await this.blogPostsService.ChangeAvailabilityAsync(blogId);
        }
        catch (InvalidOperationException)
        {
            // The post no longer exists.
            return this.NotFound(new { success = false });
        }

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

        var imageUrl = await UploadedImageStore.SaveAsync(this.webHostEnvironment.WebRootPath, input.Image!, createSizes: true);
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

        // Check the replacement image before saving anything, so a rejected image
        // does not leave the text fields half-updated.
        var hasNewImage = input.Image != null && input.Image.Length > 0;
        if (hasNewImage && !ImageFileValidator.IsValidImage(input.Image))
        {
            this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
            return this.View(input);
        }

        await this.blogPostsService.UpdateAsync(id, input.Title, input.Content);

        if (hasNewImage)
        {
            var newImageUrl = await UploadedImageStore.SaveAsync(this.webHostEnvironment.WebRootPath, input.Image!, createSizes: true);
            await this.blogPostsService.UpdateImageAsync(id, newImageUrl);

            // ImageUrl is a posted field; TryDelete only removes files inside the uploads folder.
            UploadedImageStore.TryDelete(this.webHostEnvironment.WebRootPath, input.ImageUrl);
        }

        this.SetSuccessMessage("Blog updated successfully.");
        return this.RedirectToAction("Index");
    }
}
