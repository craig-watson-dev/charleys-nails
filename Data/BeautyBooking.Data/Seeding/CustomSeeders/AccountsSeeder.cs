namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the default administrator, salon manager, and regular user accounts if they do not already exist.
    /// Idempotent: safe to run on every startup. Patches any existing unconfirmed account rather than skipping it.
    /// </summary>
    public class AccountsSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            await CreateUser(userManager, GlobalConstants.AccountsSeeding.AdminEmail, GlobalConstants.AdministratorRoleName);
            await CreateUser(userManager, GlobalConstants.AccountsSeeding.SalonManagerEmail, GlobalConstants.SalonManagerRoleName);
            await CreateUser(userManager, GlobalConstants.AccountsSeeding.UserEmail);
        }

        private static async Task CreateUser(
            UserManager<ApplicationUser> userManager, string email, string roleName = null)
        {
            var existing = await userManager.FindByEmailAsync(email);

            if (existing != null)
            {
                if (!existing.EmailConfirmed)
                {
                    existing.EmailConfirmed = true;
                    await userManager.UpdateAsync(existing);
                }

                return;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(user, GlobalConstants.AccountsSeeding.Password);

            if (result.Succeeded && roleName != null)
            {
                await userManager.AddToRoleAsync(user, roleName);
            }
        }
    }
}
