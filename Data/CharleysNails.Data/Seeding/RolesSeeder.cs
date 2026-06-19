// Data/CharleysNails.Data/Seeding/CustomSeeders/RolesSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.CustomSeeders.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the default application roles used by ASP.NET Core Identity.
    /// </summary>
    public class RolesSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(
            ApplicationDbContext dbContext,
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.AdministratorRoleName);

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.SalonManagerRoleName);

            await SeedRoleAsync(
                roleManager,
                GlobalConstants.UserRoleName);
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
