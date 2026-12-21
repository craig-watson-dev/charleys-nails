// Tests/CharleysNails.Web.Tests/Controllers/RolesControllerBuiltInRoleTests.cs

namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Areas.Administration.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.Administration;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Authorization looks roles up by name, so the built-in roles must survive the
    /// role admin page: they can be neither renamed nor deleted. Custom roles still can.
    /// </summary>
    public sealed class RolesControllerBuiltInRoleTests : IDisposable
    {
        private const string CustomRoleName = "Receptionist";

        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public RolesControllerBuiltInRoleTests()
        {
            var services = new ServiceCollection();

            services.AddLogging();
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            this.provider = services.BuildServiceProvider();
            this.scope = this.provider.CreateScope();
        }

        private RoleManager<ApplicationRole> RoleManager
            => this.scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        [Theory]
        [InlineData(GlobalConstants.AdministratorRoleName)]
        [InlineData(GlobalConstants.SalonManagerRoleName)]
        [InlineData(GlobalConstants.CustomerRoleName)]
        public async Task EditShouldNotRenameBuiltInRole(string roleName)
        {
            var role = await this.SeedRoleAsync(roleName);
            var controller = this.CreateController();

            var result = await controller.Edit(new RoleEditModel { Id = role.Id, Name = "Renamed" });

            Assert.IsType<RedirectToActionResult>(result);
            Assert.NotNull(controller.TempData["Fail"]);
            Assert.NotNull(await this.RoleManager.FindByNameAsync(roleName));
            Assert.Null(await this.RoleManager.FindByNameAsync("Renamed"));
        }

        [Theory]
        [InlineData(GlobalConstants.AdministratorRoleName)]
        [InlineData(GlobalConstants.SalonManagerRoleName)]
        [InlineData(GlobalConstants.CustomerRoleName)]
        public async Task DeleteShouldNotDeleteBuiltInRole(string roleName)
        {
            // No users hold the role, so only the built-in guard can stop the delete.
            var role = await this.SeedRoleAsync(roleName);
            var controller = this.CreateController();

            var result = await controller.Delete(role.Id);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.NotNull(controller.TempData["Fail"]);
            Assert.NotNull(await this.RoleManager.FindByNameAsync(roleName));
        }

        [Fact]
        public async Task EditShouldRenameCustomRole()
        {
            var role = await this.SeedRoleAsync(CustomRoleName);
            var controller = this.CreateController();

            await controller.Edit(new RoleEditModel { Id = role.Id, Name = "Front Desk" });

            Assert.Null(controller.TempData["Fail"]);
            Assert.NotNull(await this.RoleManager.FindByNameAsync("Front Desk"));
            Assert.Null(await this.RoleManager.FindByNameAsync(CustomRoleName));
        }

        [Fact]
        public async Task DeleteShouldDeleteUnusedCustomRole()
        {
            var role = await this.SeedRoleAsync(CustomRoleName);
            var controller = this.CreateController();

            await controller.Delete(role.Id);

            Assert.Null(controller.TempData["Fail"]);
            Assert.Null(await this.RoleManager.FindByNameAsync(CustomRoleName));
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();
        }

        private async Task<ApplicationRole> SeedRoleAsync(string roleName)
        {
            var role = new ApplicationRole(roleName);
            var result = await this.RoleManager.CreateAsync(role);
            Assert.True(result.Succeeded);
            return role;
        }

        private RolesController CreateController()
        {
            var sp = this.scope.ServiceProvider;

            var httpContext = new DefaultHttpContext
            {
                RequestServices = sp,
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, "admin-id") },
                    "Test")),
            };

            return new RolesController(
                this.RoleManager,
                sp.GetRequiredService<UserManager<ApplicationUser>>(),
                sp.GetRequiredService<ApplicationDbContext>())
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),

                // RedirectToAction reads Controller.Url; supply one directly instead of MVC's factory.
                Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor())),
            };
        }
    }
}
