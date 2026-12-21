// Tests/CharleysNails.Web.Tests/Controllers/RolesControllerUserListTests.cs

namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Areas.Administration.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Common.Pagination;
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
    /// The user-roles list is filtered, counted and paged in the database. These tests pin
    /// the behaviour the page had when it did all of that in memory.
    /// </summary>
    public sealed class RolesControllerUserListTests : IDisposable
    {
        private const int UserCount = 12;

        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public RolesControllerUserListTests()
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

        private UserManager<ApplicationUser> UserManager
            => this.scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        private RoleManager<ApplicationRole> RoleManager
            => this.scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        private ApplicationDbContext DbContext
            => this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        [Fact]
        public async Task UserRolesShouldReturnOnePageOrderedByEmail()
        {
            await this.SeedAsync();

            var model = await this.GetUsersModelAsync(pageIndex: 2);

            var size = PageSizesConstants.UserRoles;
            var expected = Enumerable.Range(1, UserCount)
                .Select(i => $"user{i:00}@example.com")
                .Skip(size)
                .Take(size);
            Assert.Equal(expected, model.Users.Select(u => u.Email));
            Assert.Equal(2, model.Users.PageIndex);
            Assert.Equal((int)Math.Ceiling(UserCount / (double)size), model.Users.TotalPages);
        }

        [Theory]
        [InlineData(999)]
        [InlineData(0)]
        [InlineData(-3)]
        public async Task UserRolesShouldClampAnOutOfRangePage(int pageIndex)
        {
            await this.SeedAsync();

            var model = await this.GetUsersModelAsync(pageIndex: pageIndex);

            var lastPage = (int)Math.Ceiling(UserCount / (double)PageSizesConstants.UserRoles);
            Assert.Equal(pageIndex > 1 ? lastPage : 1, model.Users.PageIndex);
            Assert.NotEmpty(model.Users);
        }

        [Theory]
        [InlineData("ZELDA", "user03@example.com")] // first name, different case
        [InlineData("zelda quince", "user03@example.com")] // full name
        [InlineData("  USER07@  ", "user07@example.com")] // email, padded, different case
        public async Task UserRolesShouldFilterByNameOrEmailIgnoringCase(string filter, string expectedEmail)
        {
            await this.SeedAsync();

            var model = await this.GetUsersModelAsync(emailFilter: filter);

            Assert.Equal(new[] { expectedEmail }, model.Users.Select(u => u.Email));
            Assert.Equal(1, model.Users.TotalPages);
        }

        [Fact]
        public async Task UserRolesShouldFilterByRoleAcrossAllPages()
        {
            await this.SeedAsync();

            var model = await this.GetUsersModelAsync(roleFilter: GlobalConstants.SalonManagerRoleName);

            // user02 is on page 1 and user11 on page 3 of the unfiltered list.
            Assert.Equal(
                new[] { "user02@example.com", "user11@example.com" },
                model.Users.Select(u => u.Email));
        }

        [Fact]
        public async Task UserRolesShouldReturnNothingForAnUnknownRoleOrUnmatchedFilter()
        {
            await this.SeedAsync();

            Assert.Empty((await this.GetUsersModelAsync(roleFilter: "NoSuchRole")).Users);
            Assert.Empty((await this.GetUsersModelAsync(emailFilter: "nobody-matches")).Users);
        }

        [Fact]
        public async Task UserRolesShouldListEachUsersRolesSortedWithAssignmentFlags()
        {
            await this.SeedAsync();

            var model = await this.GetUsersModelAsync();

            var both = model.Users.Single(u => u.Email == "user02@example.com");
            Assert.Equal(
                new[] { GlobalConstants.CustomerRoleName, GlobalConstants.SalonManagerRoleName },
                both.Roles);
            Assert.Equal(model.RoleNames, both.RoleAssignments.Select(a => a.RoleName));
            Assert.True(both.RoleAssignments.Single(a => a.RoleName == GlobalConstants.SalonManagerRoleName).IsAssigned);
            Assert.False(both.RoleAssignments.Single(a => a.RoleName == GlobalConstants.AdministratorRoleName).IsAssigned);

            var none = model.Users.Single(u => u.Email == "user04@example.com");
            Assert.Empty(none.Roles);
            Assert.Equal("user04@example.com", none.FullName); // no name: falls back to the email
        }

        [Fact]
        public async Task UserRolesShouldNotListSoftDeletedUsers()
        {
            await this.SeedAsync();
            await this.SoftDeleteAsync("user01@example.com");

            var model = await this.GetUsersModelAsync();

            Assert.DoesNotContain(model.Users, u => u.Email == "user01@example.com");
            Assert.Equal("user02@example.com", model.Users.First().Email);
        }

        [Fact]
        public async Task IndexShouldCountUsersPerRoleExcludingSoftDeleted()
        {
            await this.SeedAsync();
            await this.SoftDeleteAsync("user11@example.com"); // a SalonManager

            var result = await this.CreateController().Index();
            var model = Assert.IsType<RolesIndexViewModel>(Assert.IsType<ViewResult>(result).Model);

            var counts = model.Roles.ToDictionary(r => r.Name, r => r.UsersCount);
            Assert.Equal(0, counts[GlobalConstants.AdministratorRoleName]);
            Assert.Equal(1, counts[GlobalConstants.SalonManagerRoleName]);
            Assert.Equal(1, counts[GlobalConstants.CustomerRoleName]);
            Assert.Equal(0, counts["Receptionist"]);

            // Only an unused custom role can be deleted.
            Assert.True(model.Roles.Single(r => r.Name == "Receptionist").CanDelete);
            Assert.False(model.Roles.Single(r => r.Name == GlobalConstants.CustomerRoleName).CanDelete);
        }

        [Fact]
        public void UsersShouldRedirectToTheRolesPage()
        {
            // The separate Users page was removed; its URL now lands on the roles page.
            var result = this.CreateController().Users();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(RolesController.Index), redirect.ActionName);
            Assert.Null(redirect.ControllerName);
            Assert.Null(redirect.RouteValues);
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();
        }

        private async Task SeedAsync()
        {
            foreach (var roleName in new[]
                     {
                         GlobalConstants.AdministratorRoleName,
                         GlobalConstants.SalonManagerRoleName,
                         GlobalConstants.CustomerRoleName,
                         "Receptionist",
                     })
            {
                Assert.True((await this.RoleManager.CreateAsync(new ApplicationRole(roleName))).Succeeded);
            }

            // Created in reverse so the email ordering cannot come from insertion order.
            for (var i = UserCount; i >= 1; i--)
            {
                var email = $"user{i:00}@example.com";
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = i == 3 ? "Zelda" : string.Empty,
                    LastName = i == 3 ? "Quince" : string.Empty,
                };
                Assert.True((await this.UserManager.CreateAsync(user)).Succeeded);

                if (i == 2 || i == 11)
                {
                    await this.UserManager.AddToRoleAsync(user, GlobalConstants.SalonManagerRoleName);
                }

                if (i == 2)
                {
                    await this.UserManager.AddToRoleAsync(user, GlobalConstants.CustomerRoleName);
                }
            }
        }

        private async Task SoftDeleteAsync(string email)
        {
            var user = await this.DbContext.Users.SingleAsync(u => u.Email == email);
            user.IsDeleted = true;
            await this.DbContext.SaveChangesAsync();
        }

        private async Task<UserRolesIndexViewModel> GetUsersModelAsync(
            string emailFilter = "",
            string roleFilter = "",
            int pageIndex = 1)
        {
            var result = await this.CreateController().Index(emailFilter, roleFilter, pageIndex, showUserRoles: true);
            var model = Assert.IsType<RolesIndexViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.True(model.ShowUserRoles);
            return model.UserRoles;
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

            return new RolesController(this.RoleManager, this.UserManager, this.DbContext)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),
                Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor())),
            };
        }
    }
}
