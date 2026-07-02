// Data/CharleysNails.Data/Seeding/RolesSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the default application roles used by ASP.NET Core Identity.
    /// </summary>
    public class RolesSeeder : ISeeder
    {
        private const string LegacyUserRoleName = "User";

        /// <inheritdoc/>
        public async Task SeedAsync(
            ApplicationDbContext dbContext,
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await RenameLegacyUserRoleAsync(roleManager, userManager);

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.AdministratorRoleName);

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.SalonManagerRoleName);

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.CustomerRoleName);
        }

        private static async Task RenameLegacyUserRoleAsync(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var legacyRole = await roleManager.FindByNameAsync(LegacyUserRoleName);

            if (legacyRole == null)
            {
                return;
            }

            var customerRole = await roleManager.FindByNameAsync(GlobalConstants.CustomerRoleName);

            if (customerRole == null)
            {
                legacyRole.Name = GlobalConstants.CustomerRoleName;
                var renameResult = await roleManager.UpdateAsync(legacyRole);

                if (!renameResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(
                            Environment.NewLine,
                            renameResult.Errors.Select(e => e.Description)));
                }

                return;
            }

            var legacyUsers = await userManager.GetUsersInRoleAsync(LegacyUserRoleName);
            foreach (var user in legacyUsers)
            {
                if (!await userManager.IsInRoleAsync(user, GlobalConstants.CustomerRoleName))
                {
                    await userManager.AddToRoleAsync(user, GlobalConstants.CustomerRoleName);
                }

                await userManager.RemoveFromRoleAsync(user, LegacyUserRoleName);
            }

            var deleteResult = await roleManager.DeleteAsync(legacyRole);
            if (!deleteResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(
                        Environment.NewLine,
                        deleteResult.Errors.Select(e => e.Description)));
            }
        }

        /// <summary>
        /// Seeds an ASP.NET Core Identity role if it does not already exist.
        /// </summary>
        /// <param name="roleManager">
        /// The ASP.NET Core Identity role manager.
        /// </param>
        /// <param name="roleName">
        /// The role name to seed.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous seeding operation.
        /// </returns>
        private static async Task SeedRoleAsync(
            RoleManager<ApplicationRole> roleManager,
            string roleName)
        {
            var role = await roleManager.FindByNameAsync(roleName);

            if (role != null)
            {
                return;
            }

            var result =
                await roleManager.CreateAsync(new ApplicationRole(roleName));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description)));
            }
        }
    }
}
