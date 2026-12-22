// Tests/CharleysNails.Web.Tests/Controllers/BlogsControllerTests.cs
namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Web.Areas.Staff.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// A rejected image must not leave a blog edit half saved, and toggling a post that no
    /// longer exists must be answered with 404.
    /// </summary>
    public sealed class BlogsControllerTests : IDisposable
    {
        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public BlogsControllerTests()
        {
            var databaseName = Guid.NewGuid().ToString();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(databaseName));
            services.AddIdentityCore<ApplicationUser>().AddEntityFrameworkStores<ApplicationDbContext>();
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddSingleton<ISystemClock>(new FakeClock(new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero)));
            services.AddTransient<IBlogPostsService, BlogPostsService>();

            this.provider = services.BuildServiceProvider();
            this.scope = this.provider.CreateScope();
        }

        [Fact]
        public async Task EditBlogShouldSaveNothingWhenTheReplacementImageIsRejected()
        {
            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var post = new BlogPost { Title = "Original", Content = "Original content", Slug = "original", AuthorId = "a", ImageUrl = "/x.png" };
            db.BlogPosts.Add(post);
            await db.SaveChangesAsync();
            var controller = this.CreateController();

            var notAnImage = System.Text.Encoding.ASCII.GetBytes("this is plain text, not an image");
            var result = await controller.EditBlog(post.Id, new BlogPostInputModel
            {
                Id = post.Id,
                Title = "Renamed",
                Content = "Changed content",
                Image = new FormFile(new MemoryStream(notAnImage), 0, notAnImage.Length, "Image", "fake.png"),
            });

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            var saved = await db.BlogPosts.AsNoTracking().SingleAsync(x => x.Id == post.Id);
            Assert.Equal("Original", saved.Title);
            Assert.Equal("Original content", saved.Content);
        }

        [Fact]
        public async Task ToggleBlogShouldReturnNotFoundForAnUnknownPost()
        {
            var result = await this.CreateController().ToggleBlog(987654);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();
        }

        private BlogsController CreateController()
        {
            var sp = this.scope.ServiceProvider;
            var httpContext = new DefaultHttpContext { RequestServices = sp };

            return new BlogsController(
                sp.GetRequiredService<IBlogPostsService>(),
                sp.GetRequiredService<UserManager<ApplicationUser>>(),
                new FakeWebHostEnvironment(Path.Combine(Path.GetTempPath(), "cn-blogs-tests")))
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),
            };
        }
    }
}
