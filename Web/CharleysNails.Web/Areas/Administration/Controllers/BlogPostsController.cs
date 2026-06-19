//namespace CharleysNails.Web.Areas.Administration.Controllers
//{
//    using System;
//    using System.IO;
//    using System.Threading.Tasks;

//    using CharleysNails.Data.Common;
//    using CharleysNails.Services.Data.BlogPosts;
//    using CharleysNails.Web.Helpers;
//    using CharleysNails.Web.ViewModels.BlogPosts;
//    using Microsoft.AspNetCore.Hosting;
//    using Microsoft.AspNetCore.Identity;
//    using Microsoft.AspNetCore.Mvc;

//    public class BlogPostsController : AdministrationController
//    {
//        private readonly IBlogPostsService blogPostsService;
//        private readonly IWebHostEnvironment webHostEnvironment;

//        public BlogPostsController(
//            IBlogPostsService blogPostsService,
//            IWebHostEnvironment webHostEnvironment,
//            RoleManager<IdentityRole> roleManager,
//            UserManager<IdentityUser> userManager)
//            : base(roleManager, userManager)
//        {
//            this.blogPostsService = blogPostsService;
//            this.webHostEnvironment = webHostEnvironment;
//        }

//        public async Task<IActionResult> Index()
//        {
//            var viewModel = new BlogPostsListViewModel
//            {
//                BlogPosts = await this.blogPostsService.GetAllAsync(),
//            };
//            return this.View(viewModel);
//        }

//        public IActionResult AddBlogPost()
//        {
//            return this.View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> AddBlogPost(BlogPostInputModel input)
//        {
//            if (!this.ModelState.IsValid)
//            {
//                return this.View(input);
//            }

//            if (input.Image != null && input.Image.Length > 0 && !ImageFileValidator.IsValidImage(input.Image))
//            {
//                this.ModelState.AddModelError(nameof(input.Image), ImageFileValidator.ErrorMessage);
//                return this.View(input);
//            }

//            string imageUrl = GlobalConstants.Images.SummerHealthyHair;

//            if (input.Image != null && input.Image.Length > 0)
//            {
//                var uploadsFolder = Path.Combine(this.webHostEnvironment.WebRootPath, "Images", "uploads");
//                Directory.CreateDirectory(uploadsFolder);
//                var extension = Path.GetExtension(input.Image.FileName);
//                var fileName = Guid.NewGuid().ToString("N") + extension;
//                var filePath = Path.Combine(uploadsFolder, fileName);

//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await input.Image.CopyToAsync(stream);
//                }

//                imageUrl = "/Images/uploads/" + fileName;
//            }

//            await this.blogPostsService.AddAsync(input.Title, input.Content, input.Author, imageUrl);
//            return this.RedirectToAction("Index");
//        }

//        [HttpPost]
//        public async Task<IActionResult> DeleteBlogPost(int id)
//        {
//            if (id <= GlobalConstants.SeededDataCounts.BlogPosts)
//            {
//                return this.RedirectToAction("Index");
//            }

//            await this.blogPostsService.DeleteAsync(id);
//            return this.RedirectToAction("Index");
//        }
//    }
//}
