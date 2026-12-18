// Tests/CharleysNails.Web.Tests/Controllers/SalonsControllerEditTests.cs

namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.IO;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Web.Areas.Staff.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.Salons;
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
    /// The salon edit form posts its own Id. An Id that matches no salon must be answered with
    /// 404 for both roles, and a manager must not be able to change the protected fields.
    /// </summary>
    public sealed class SalonsControllerEditTests : IDisposable
    {
        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public SalonsControllerEditTests()
        {
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddTransient<ISalonsService, SalonsService>();

            this.provider = services.BuildServiceProvider();
            this.scope = this.provider.CreateScope();
        }

        [Theory]
        [InlineData(GlobalConstants.SalonManagerRoleName)]
        [InlineData(GlobalConstants.AdministratorRoleName)]
        public async Task EditShouldReturnNotFoundForAnUnknownSalonId(string role)
        {
            await this.SeedSalonAsync();
            var controller = this.CreateController(role);

            var result = await controller.Edit(Input(987654));

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task ManagerEditShouldChangeContactDetailsButNotProtectedFields()
        {
            var salonId = await this.SeedSalonAsync();
            var controller = this.CreateController(GlobalConstants.SalonManagerRoleName);

            var result = await controller.Edit(Input(salonId));

            Assert.IsType<RedirectToActionResult>(result);
            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Salons.AsNoTracking().SingleAsync(x => x.Id == salonId);
            Assert.Equal("Original Name", saved.Name);
            Assert.Equal("Original City", saved.City);
            Assert.Equal("Original Address", saved.Address);
            Assert.Equal("555-0199", saved.Phone);
            Assert.Equal("new@example.com", saved.ContactEmail);
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();
        }

        private static SalonEditModel Input(int id)
            => new SalonEditModel
            {
                Id = id,
                Name = "Posted Name",
                City = "Posted City",
                Address = "Posted Address",
                Phone = "555-0199",
                ContactEmail = "new@example.com",
            };

        private SalonsController CreateController(string role)
        {
            var sp = this.scope.ServiceProvider;
            var identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, "user-1"), new Claim(ClaimTypes.Role, role) },
                "Test");
            var httpContext = new DefaultHttpContext
            {
                RequestServices = sp,
                User = new ClaimsPrincipal(identity),
            };

            return new SalonsController(
                sp.GetRequiredService<ISalonsService>(),
                new FakeWebHostEnvironment(Path.Combine(Path.GetTempPath(), "cn-salons-tests")))
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),
                Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor())),
            };
        }

        private async Task<int> SeedSalonAsync()
        {
            var db = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var salon = new Salon
            {
                Name = "Original Name",
                City = "Original City",
                Address = "Original Address",
                Phone = "555-0100",
                ContactEmail = "old@example.com",
                ImageUrl = "/Images/Brand/HeaderBrand.png",
            };

            await db.Salons.AddAsync(salon);
            await db.SaveChangesAsync();

            return salon.Id;
        }
    }
}
