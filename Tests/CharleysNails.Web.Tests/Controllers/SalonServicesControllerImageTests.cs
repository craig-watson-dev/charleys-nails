// Tests/CharleysNails.Web.Tests/Controllers/SalonServicesControllerImageTests.cs

namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Web.Areas.Staff.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.SalonServices;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The old-image cleanup in EditService builds its delete path from the posted ImageUrl
    /// field. These tests make sure that path can never escape the uploads folder.
    /// </summary>
    public sealed class SalonServicesControllerImageTests : IDisposable
    {
        // Minimal PNG signature: enough for ImageFileValidator's header check.
        private static readonly byte[] PngBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 };

        private readonly string tempRoot;
        private readonly string webRoot;
        private readonly string uploadsFolder;
        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public SalonServicesControllerImageTests()
        {
            this.tempRoot = Path.Combine(Path.GetTempPath(), "cn-tests-" + Guid.NewGuid().ToString("N"));
            this.webRoot = Path.Combine(this.tempRoot, "wwwroot");
            this.uploadsFolder = Path.Combine(this.webRoot, "Images", "Uploads");
            Directory.CreateDirectory(this.uploadsFolder);

            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddTransient<IServicesService, ServicesService>();

            this.provider = services.BuildServiceProvider();
            this.scope = this.provider.CreateScope();
        }

        [Fact]
        public async Task EditServiceShouldNotDeleteFilesOutsideUploadsFolder()
        {
            // A file next to wwwroot, standing in for appsettings.json or similar.
            var sentinel = Path.Combine(this.tempRoot, "secret.txt");
            await File.WriteAllTextAsync(sentinel, "do not delete");

            var serviceId = await this.SeedServiceAsync("/Images/Uploads/current.png");
            var controller = this.CreateController();

            await controller.EditService(serviceId, this.EditInput(serviceId, "/Images/Uploads/../../../secret.txt"));

            Assert.True(File.Exists(sentinel), "Traversal path in ImageUrl deleted a file outside the uploads folder.");
        }

        [Fact]
        public async Task EditServiceShouldStillDeleteThePreviousUploadedImage()
        {
            var oldFile = Path.Combine(this.uploadsFolder, "old.png");
            await File.WriteAllBytesAsync(oldFile, PngBytes);

            var serviceId = await this.SeedServiceAsync("/Images/Uploads/old.png");
            var controller = this.CreateController();

            var result = await controller.EditService(serviceId, this.EditInput(serviceId, "/Images/Uploads/old.png"));

            Assert.IsType<RedirectToActionResult>(result);
            Assert.False(File.Exists(oldFile));
        }

        [Fact]
        public async Task EditServiceShouldSaveNothingWhenTheReplacementImageIsRejected()
        {
            var serviceId = await this.SeedServiceAsync("/Images/Uploads/current.png");
            var controller = this.CreateController();

            var notAnImage = System.Text.Encoding.ASCII.GetBytes("this is plain text, not an image");
            var input = this.EditInput(serviceId, "/Images/Uploads/current.png");
            input.Name = "Renamed";
            input.Price = 99.00m;
            input.Image = new FormFile(new MemoryStream(notAnImage), 0, notAnImage.Length, "Image", "fake.png");

            var result = await controller.EditService(serviceId, input);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);

            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Services.AsNoTracking().SingleAsync(x => x.Id == serviceId);
            Assert.Equal("Manicure", saved.Name);
            Assert.Equal(40.00m, saved.Price);
            Assert.Equal("/Images/Uploads/current.png", saved.ImageUrl);
        }

        [Fact]
        public async Task ToggleServiceShouldReturnNotFoundForAnUnknownService()
        {
            var controller = this.CreateController();

            var result = await controller.ToggleService(987654);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task ToggleServiceShouldFlipAvailabilityForAKnownService()
        {
            var serviceId = await this.SeedServiceAsync("/Images/Uploads/current.png");
            var controller = this.CreateController();

            var result = await controller.ToggleService(serviceId);

            Assert.IsType<JsonResult>(result);
            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.False((await db.Services.AsNoTracking().SingleAsync(x => x.Id == serviceId)).IsAvailable);
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();

            if (Directory.Exists(this.tempRoot))
            {
                Directory.Delete(this.tempRoot, recursive: true);
            }
        }

        private SalonServiceInputModel EditInput(int id, string postedImageUrl)
            => new SalonServiceInputModel
            {
                Id = id,
                Name = "Manicure",
                Description = "Test",
                Price = 40.00m,
                DurationMinutes = 30,
                ImageUrl = postedImageUrl,
                Image = new FormFile(new MemoryStream(PngBytes), 0, PngBytes.Length, "Image", "new.png"),
            };

        private SalonServicesController CreateController()
        {
            var sp = this.scope.ServiceProvider;
            var httpContext = new DefaultHttpContext { RequestServices = sp };

            return new SalonServicesController(
                sp.GetRequiredService<IServicesService>(),
                new FakeWebHostEnvironment(this.webRoot))
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),
                Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor())),
            };
        }

        private async Task<int> SeedServiceAsync(string imageUrl)
        {
            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var service = new Service
            {
                Name = "Manicure",
                Description = "Test",
                DurationMinutes = 30,
                Price = 40.00m,
                ImageUrl = imageUrl,
                IsAvailable = true,
            };

            await db.Services.AddAsync(service);
            await db.SaveChangesAsync();

            return service.Id;
        }
    }
}
