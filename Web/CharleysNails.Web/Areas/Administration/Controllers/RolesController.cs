namespace CharleysNails.Web.Areas.Administration.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Demo;
    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Common.Pagination;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class RolesController : AdministrationController
    {
        private const string BuiltInRoleMessage =
            "Built-in roles cannot be renamed or deleted.";

        // Authorization checks and seeding look these roles up by name, so renaming or
        // deleting one would lock users out of the areas it guards.
        private static readonly HashSet<string> BuiltInRoleNames = new(System.StringComparer.OrdinalIgnoreCase)
        {
            GlobalConstants.AdministratorRoleName,
            GlobalConstants.SalonManagerRoleName,
            GlobalConstants.CustomerRoleName,
        };

        private readonly RoleManager<ApplicationRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ApplicationDbContext dbContext;

        public RolesController(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index(
            string emailFilter = "",
            string roleFilter = "",
            int pageIndex = 1,
            string openUserId = "",
            bool showUserRoles = false)
        {
            var viewModel = await this.BuildRolesIndexViewModelAsync(
                emailFilter: emailFilter,
                roleFilter: roleFilter,
                pageIndex: pageIndex,
                openUserId: openUserId,
                showUserRoles: showUserRoles);
            return this.View(viewModel);
        }

        public async Task<IActionResult> Edit(string id, [FromServices] DemoOptions demo)
        {
            var role = await this.roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return this.NotFound();
            }

            // Demo accounts get the form read-only, so they may open any role.
            if (IsBuiltInRole(role.Name) && !demo.IsLockedAccount(this.User))
            {
                this.SetFailMessage(BuiltInRoleMessage);
                return this.RedirectToAction(nameof(this.Index));
            }

            var model = new RoleEditModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RoleEditModel input)
        {
            if (!this.ModelState.IsValid)
            {
                this.SetFailMessage("Enter a valid role name.");
                return this.RedirectToAction(nameof(this.Index));
            }

            var role = await this.roleManager.FindByIdAsync(input.Id);
            if (role == null)
            {
                return this.NotFound();
            }

            if (IsBuiltInRole(role.Name))
            {
                this.SetFailMessage(BuiltInRoleMessage);
                return this.RedirectToAction(nameof(this.Index));
            }

            var newRoleName = input.Name.Trim();
            var existingRole = await this.roleManager.FindByNameAsync(newRoleName);
            if (existingRole != null && existingRole.Id != role.Id)
            {
                this.SetFailMessage("A role with this name already exists.");
                return this.RedirectToAction(nameof(this.Index));
            }

            role.Name = newRoleName;
            var result = await this.roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                this.SetFailMessage(this.GetIdentityErrorMessage(result));
                return this.RedirectToAction(nameof(this.Index));
            }

            this.SetSuccessMessage($"Role '{newRoleName}' was updated.");
            return this.RedirectToAction(nameof(this.Index));
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind(Prefix = "NewRole")] RoleInputModel newRole)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(nameof(this.Index), await this.BuildRolesIndexViewModelAsync(newRole: newRole));
            }

            var roleName = newRole.Name.Trim();
            if (await this.roleManager.RoleExistsAsync(roleName))
            {
                this.ModelState.AddModelError(
                    $"{nameof(RolesIndexViewModel.NewRole)}.{nameof(RoleInputModel.Name)}",
                    "A role with this name already exists.");
                return this.View(nameof(this.Index), await this.BuildRolesIndexViewModelAsync(newRole: newRole));
            }

            var result = await this.roleManager.CreateAsync(new ApplicationRole(roleName));
            if (!result.Succeeded)
            {
                this.AddIdentityErrors(result);
                return this.View(nameof(this.Index), await this.BuildRolesIndexViewModelAsync(newRole: newRole));
            }

            this.SetSuccessMessage($"Role '{roleName}' was created.");
            return this.RedirectToAction(nameof(this.Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await this.roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return this.NotFound();
            }

            var roleName = role.Name ?? string.Empty;
            if (IsBuiltInRole(roleName))
            {
                this.SetFailMessage(BuiltInRoleMessage);
                return this.RedirectToAction(nameof(this.Index));
            }

            var usersInRole = await this.userManager.GetUsersInRoleAsync(roleName);
            if (usersInRole.Count > 0)
            {
                this.SetFailMessage("Unassign this role from all users before deleting it.");
                return this.RedirectToAction(nameof(this.Index));
            }

            var result = await this.roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                this.AddIdentityErrors(result);
                return this.View(nameof(this.Index), await this.BuildRolesIndexViewModelAsync());
            }

            this.SetSuccessMessage($"Role '{roleName}' was deleted.");
            return this.RedirectToAction(nameof(this.Index));
        }

        // The user-roles list used to have its own page; it is now a section of Index.
        // Kept so old links and bookmarks to /Administration/Roles/Users still work.
        public IActionResult Users() => this.RedirectToAction(nameof(this.Index));

        public async Task<IActionResult> ManageUser(string id)
        {
            var user = await this.userManager.FindByIdAsync(id);
            if (user == null)
            {
                return this.NotFound();
            }

            var model = await this.BuildManageUserRolesViewModelAsync(user);
            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(string userId, string roleName, string? returnUrl = null)
        {
            var user = await this.userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return this.NotFound();
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                this.SetFailMessage("Select a role to assign.");
                return this.RedirectAfterRoleChange(userId, returnUrl);
            }

            if (!await this.roleManager.RoleExistsAsync(roleName))
            {
                this.SetFailMessage("The selected role does not exist.");
                return this.RedirectAfterRoleChange(userId, returnUrl);
            }

            if (!await this.userManager.IsInRoleAsync(user, roleName))
            {
                var result = await this.userManager.AddToRoleAsync(user, roleName);
                if (!result.Succeeded)
                {
                    this.SetFailMessage(this.GetIdentityErrorMessage(result));
                    return this.RedirectAfterRoleChange(userId, returnUrl);
                }
            }

            this.SetSuccessMessage($"Role '{roleName}' was assigned to {user.Email}.");
            return this.RedirectAfterRoleChange(userId, returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> UnassignRole(string userId, string roleName, string? returnUrl = null)
        {
            var user = await this.userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return this.NotFound();
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                this.SetFailMessage("Select a role to unassign.");
                return this.RedirectAfterRoleChange(userId, returnUrl);
            }

            if (user.Id == this.userManager.GetUserId(this.User) &&
                roleName == GlobalConstants.AdministratorRoleName)
            {
                this.SetFailMessage("You cannot remove your own Administrator role.");
                return this.RedirectAfterRoleChange(userId, returnUrl);
            }

            if (await this.userManager.IsInRoleAsync(user, roleName))
            {
                var result = await this.userManager.RemoveFromRoleAsync(user, roleName);
                if (!result.Succeeded)
                {
                    this.SetFailMessage(this.GetIdentityErrorMessage(result));
                    return this.RedirectAfterRoleChange(userId, returnUrl);
                }
            }

            this.SetSuccessMessage($"Role '{roleName}' was removed from {user.Email}.");

            return this.RedirectAfterRoleChange(userId, returnUrl);
        }

        private static bool IsBuiltInRole(string? roleName)
            => roleName != null && BuiltInRoleNames.Contains(roleName);

        private static string GetFullName(
            string? firstName, string? lastName, string? email, string? userName, string id)
        {
            var fullName = $"{firstName} {lastName}".Trim();
            return string.IsNullOrWhiteSpace(fullName) ? email ?? userName ?? id : fullName;
        }

        private IActionResult RedirectAfterRoleChange(string userId, string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && this.Url.IsLocalUrl(returnUrl))
            {
                return this.LocalRedirect(returnUrl);
            }

            return this.RedirectToAction(nameof(this.ManageUser), new { id = userId });
        }

        private async Task<RolesIndexViewModel> BuildRolesIndexViewModelAsync(
            RoleInputModel? newRole = null,
            string emailFilter = "",
            string roleFilter = "",
            int pageIndex = 1,
            string openUserId = "",
            bool showUserRoles = false)
        {
            var roles = await this.roleManager.Roles
                .OrderBy(r => r.Name)
                .ToListAsync();
            var rows = new List<RoleListItemViewModel>();
            var model = new RolesIndexViewModel
            {
                NewRole = newRole ?? new RoleInputModel(),
                ShowUserRoles = showUserRoles,
                UserRoles = await this.BuildUserRolesIndexViewModelAsync(
                    emailFilter,
                    roleFilter,
                    pageIndex,
                    openUserId),
            };

            // One grouped count for all roles. Joining to Users applies the soft-delete
            // filter, so deleted accounts are not counted.
            var usersCountByRoleId = await this.dbContext.UserRoles
                .Join(this.dbContext.Users, ur => ur.UserId, u => u.Id, (ur, u) => ur.RoleId)
                .GroupBy(roleId => roleId)
                .Select(g => new { RoleId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.RoleId, x => x.Count);

            foreach (var role in roles)
            {
                usersCountByRoleId.TryGetValue(role.Id, out var usersCount);

                rows.Add(new RoleListItemViewModel
                {
                    Id = role.Id,
                    Name = role.Name ?? string.Empty,
                    UsersCount = usersCount,
                    CanEdit = !IsBuiltInRole(role.Name),
                    CanDelete = usersCount == 0 && !IsBuiltInRole(role.Name),
                });
            }

            model.Roles = new PaginatedList<RoleListItemViewModel>(
                rows,
                rows.Count,
                1,
                System.Math.Max(1, rows.Count));
            return model;
        }

        private async Task<UserRolesIndexViewModel> BuildUserRolesIndexViewModelAsync(
            string emailFilter = "",
            string roleFilter = "",
            int pageIndex = 1,
            string openUserId = "")
        {
            // Filter, count and page in the database, then load roles for the visible page only.
            var usersQuery = this.dbContext.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(emailFilter))
            {
                // Lower-cased on both sides so the match ignores case on every provider.
                var userFilter = emailFilter.Trim().ToLower();
                usersQuery = usersQuery.Where(u =>
                    (u.FirstName + " " + u.LastName).ToLower().Contains(userFilter) ||
                    (u.Email ?? u.UserName ?? string.Empty).ToLower().Contains(userFilter));
            }

            if (!string.IsNullOrWhiteSpace(roleFilter))
            {
                usersQuery = usersQuery.Where(u =>
                    this.dbContext.UserRoles.Any(ur =>
                        ur.UserId == u.Id &&
                        this.dbContext.Roles.Any(r => r.Id == ur.RoleId && r.Name == roleFilter)));
            }

            const int pageSize = PageSizesConstants.UserRoles;
            var totalUsers = await usersQuery.CountAsync();
            var totalPages = (int)System.Math.Ceiling(totalUsers / (double)pageSize);
            var safePage = System.Math.Max(1, System.Math.Min(pageIndex, System.Math.Max(1, totalPages)));

            var pageUsers = await usersQuery
                .OrderBy(u => u.Email)
                .ThenBy(u => u.Id)
                .Skip((safePage - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new { u.Id, u.Email, u.UserName, u.FirstName, u.LastName })
                .ToListAsync();

            var pageUserIds = pageUsers.Select(u => u.Id).ToList();
            var pageUserRoles = await this.dbContext.UserRoles
                .Where(ur => pageUserIds.Contains(ur.UserId))
                .Join(
                    this.dbContext.Roles,
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => new { ur.UserId, RoleName = r.Name })
                .ToListAsync();
            var rolesByUserId = pageUserRoles.ToLookup(x => x.UserId, x => x.RoleName ?? string.Empty);

            var rows = pageUsers
                .Select(u => new UserRolesUserViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? u.UserName ?? string.Empty,
                    FullName = GetFullName(u.FirstName, u.LastName, u.Email, u.UserName, u.Id),
                    Roles = rolesByUserId[u.Id].OrderBy(r => r).ToList(),
                })
                .ToList();

            var roleNames = await this.roleManager.Roles
                .OrderBy(r => r.Name)
                .Select(r => r.Name ?? string.Empty)
                .ToListAsync();
            var model = new UserRolesIndexViewModel
            {
                EmailFilter = emailFilter,
                RoleFilter = roleFilter,
                OpenUserId = openUserId,
                RoleNames = roleNames,
                Users = new PaginatedList<UserRolesUserViewModel>(rows, totalUsers, safePage, pageSize),
            };

            var currentUserId = this.userManager.GetUserId(this.User);
            foreach (var userRow in model.Users)
            {
                var assignedRoles = new HashSet<string>(userRow.Roles);
                foreach (var roleName in roleNames)
                {
                    userRow.RoleAssignments.Add(new UserRoleAssignmentViewModel
                    {
                        RoleName = roleName,
                        IsAssigned = assignedRoles.Contains(roleName),
                        CanUnassign = userRow.Id != currentUserId ||
                            roleName != GlobalConstants.AdministratorRoleName,
                    });
                }
            }

            return model;
        }

        private async Task<ManageUserRolesViewModel> BuildManageUserRolesViewModelAsync(ApplicationUser user)
        {
            var roles = await this.roleManager.Roles
                .OrderBy(r => r.Name)
                .ToListAsync();
            var userRoles = new HashSet<string>(await this.userManager.GetRolesAsync(user));

            var model = new ManageUserRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                FullName = GetFullName(user.FirstName, user.LastName, user.Email, user.UserName, user.Id),
            };

            foreach (var role in roles)
            {
                var roleName = role.Name ?? string.Empty;
                model.Roles.Add(new UserRoleAssignmentViewModel
                {
                    RoleName = roleName,
                    IsAssigned = userRoles.Contains(roleName),
                    CanUnassign = user.Id != this.userManager.GetUserId(this.User) ||
                        roleName != GlobalConstants.AdministratorRoleName,
                });
            }

            return model;
        }

        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private string GetIdentityErrorMessage(IdentityResult result)
            => string.Join(" ", result.Errors.Select(e => e.Description));
    }
}
