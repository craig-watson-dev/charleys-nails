namespace BeautyBooking.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common;
    using BeautyBooking.Web.Controllers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    [Area("Administration")]
    public abstract class AdministrationController : BaseController
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<IdentityUser> userManager;

        public AdministrationController(
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        /*********************************
        Roles CRUD
        *********************************/

        // GET /Administration/Roles
        [NonAction]
        public async Task<IActionResult> Index()
        {
            var roles = await this.roleManager.Roles.ToListAsync();
            return this.View(roles);
        }

        // GET /Administration/CreateRole
        [NonAction]
        public IActionResult CreateRole()
        {
            return this.View();
        }

        // POST /Administration/CreateRole
        [NonAction]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                this.ModelState.AddModelError(string.Empty, "Role name cannot be empty.");
                return this.View();
            }

            var result = await this.roleManager.CreateAsync(new IdentityRole(roleName));

            if (result.Succeeded)
            {
                return this.RedirectToAction(nameof(this.Index));
            }

            foreach (var error in result.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }

            return this.View();
        }

        // GET /Administration/EditRole/id
        [NonAction]
        public async Task<IActionResult> EditRole(string id)
        {
            var role = await this.roleManager.FindByIdAsync(id);

            if (role == null)
            {
                return this.NotFound();
            }

            return this.View(role);
        }

        // POST /Administration/EditRole
        [NonAction]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(string id, string roleName)
        {
            var role = await this.roleManager.FindByIdAsync(id);

            if (role == null)
            {
                return this.NotFound();
            }

            role.Name = roleName;
            var result = await this.roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                return this.RedirectToAction(nameof(this.Index));
            }

            foreach (var error in result.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }

            return this.View(role);
        }

        // POST /Administration/DeleteRole/id
        [NonAction]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var role = await this.roleManager.FindByIdAsync(id);

            if (role == null)
            {
                return this.NotFound();
            }

            await this.roleManager.DeleteAsync(role);
            return this.RedirectToAction(nameof(this.Index));
        }

        /*********************************
        UserRoles CRUD
        *********************************/

        // GET /Administration/UserRoles/userId
        [NonAction]
        public async Task<IActionResult> UserRoles(string userId)
        {
            var user = await this.userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return this.NotFound();
            }

            var userRoles = await this.userManager.GetRolesAsync(user);
            var allRoles = await this.roleManager.Roles.ToListAsync();

            this.ViewBag.User = user;
            this.ViewBag.UserRoles = userRoles;
            this.ViewBag.AllRoles = allRoles;

            return this.View();
        }

        // POST /Administration/AssignRole
        [NonAction]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            var user = await this.userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return this.NotFound();
            }

            if (!await this.userManager.IsInRoleAsync(user, roleName))
            {
                await this.userManager.AddToRoleAsync(user, roleName);
            }

            return this.RedirectToAction(nameof(this.UserRoles), new { userId });
        }

        // POST /Administration/RemoveRole
        [NonAction]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(string userId, string roleName)
        {
            var user = await this.userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return this.NotFound();
            }

            if (await this.userManager.IsInRoleAsync(user, roleName))
            {
                await this.userManager.RemoveFromRoleAsync(user, roleName);
            }

            return this.RedirectToAction(nameof(this.UserRoles), new { userId });
        }
    }
}
