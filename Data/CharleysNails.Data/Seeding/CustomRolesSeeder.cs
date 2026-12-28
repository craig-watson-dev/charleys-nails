// Data/CharleysNails.Data/Seeding/CustomRolesSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds a custom role as demo data, so the Roles page has one that can be renamed and
    /// deleted. It gives no access to anything; the built-in roles are in <see cref="RolesSeeder"/>.
    /// </summary>
    public class CustomRolesSeeder : ISeeder
    {
        /// <summary>
        /// The name of the seeded custom role.
        /// </summary>
        public const string ReceptionistRoleName = "Receptionist";

        /// <inheritdoc/>
        public async Task SeedAsync(
            ApplicationDbContext dbContext,
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            if (await roleManager.RoleExistsAsync(ReceptionistRoleName))
            {
                return;
            }

            var result = await roleManager.CreateAsync(new ApplicationRole(ReceptionistRoleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
            }
        }
    }
}
