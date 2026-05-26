namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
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
            var config = serviceProvider.GetRequiredService<IConfiguration>();

            var adminEmail   = config["SeedAccounts:AdminEmail"]   ?? throw new InvalidOperationException("SeedAccounts:AdminEmail is not configured.");
            var managerEmail = config["SeedAccounts:ManagerEmail"] ?? throw new InvalidOperationException("SeedAccounts:ManagerEmail is not configured.");
            var userEmail    = config["SeedAccounts:UserEmail"]    ?? throw new InvalidOperationException("SeedAccounts:UserEmail is not configured.");
            var password     = config["SeedAccounts:Password"]     ?? throw new InvalidOperationException("SeedAccounts:Password is not configured. Set it via: dotnet user-secrets set \"SeedAccounts:Password\" \"<password>\"");

            // TODO: Replace empty name/phone strings with real details once confirmed.
            await CreateUser(userManager, adminEmail, password, GlobalConstants.AdministratorRoleName, firstName: "", lastName: "", phoneNumber: "");
            await CreateUser(userManager, managerEmail, password, GlobalConstants.SalonManagerRoleName, firstName: "", lastName: "", phoneNumber: "");
            await CreateUser(userManager, userEmail, password, firstName: "", lastName: "", phoneNumber: "");
        }

        private static async Task CreateUser(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string roleName = null,
            string firstName = "",
            string lastName = "",
            string phoneNumber = "")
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
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
            };

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded && roleName != null)
            {
                await userManager.AddToRoleAsync(user, roleName);
            }
        }
    }
}
