namespace BeautyBooking.Data.Seeding
{
    using System;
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
            var config = serviceProvider.GetRequiredService<IConfiguration>();

            var password = config["SeedAccounts:Password"] ?? throw new InvalidOperationException("SeedAccounts:Password is not configured. Set it via: dotnet user-secrets set \"SeedAccounts:Password\" \"<password>\"");

            // Demo accounts
            await CreateUser(userManager, "admin@example.com",           password, GlobalConstants.AdministratorRoleName, "Alex",   "Admin", "604 555 0100");
            await CreateUser(userManager, "jordan.lee@example.com",         password, firstName: "Jordan",  lastName: "Lee",  phoneNumber: "604 555 0104");
            await CreateUser(userManager, "manager@example.com",        password, GlobalConstants.SalonManagerRoleName,  "Morgan", "Manager", "604 555 0101");
            // Generic test accounts
            await CreateUser(userManager, "admin@example.com",         password, GlobalConstants.AdministratorRoleName, "Admin",   "One",    "604 111 2222");
            await CreateUser(userManager, "manager@example.com",       password, GlobalConstants.SalonManagerRoleName,  "Manager", "One",    "604 333 4444");
            await CreateUser(userManager, "sam.patel@example.com",             password, firstName: "Sam",    lastName: "Patel", phoneNumber: "604 555 0105");
            await CreateUser(userManager, "admintwo@admin.com",              password, GlobalConstants.AdministratorRoleName, "Admin",   "Two",    "604 777 8888");
            await CreateUser(userManager, "managertwo@manager.com",          password, GlobalConstants.SalonManagerRoleName,  "Manager", "Two",    "604 999 0000");
            await CreateUser(userManager, "casey.customer@example.com",           password, firstName: "Casey",    lastName: "Customer", phoneNumber: "604 555 0103");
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
