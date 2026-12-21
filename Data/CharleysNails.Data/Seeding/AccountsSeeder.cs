// Data/CharleysNails.Data/Seeding/AccountsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the application's default user accounts and roles.
    /// </summary>
    public class AccountsSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var password = configuration["SeedAccounts:Password"]
                ?? throw new InvalidOperationException(
                    "SeedAccounts:Password is not configured.");

            // Fictitious demo accounts. example.com is reserved for documentation, so these
            // addresses can never belong to a real person; the phone numbers are 555 numbers.
            await CreateUserAsync(
                userManager,
                "manager@example.com",
                password,
                GlobalConstants.SalonManagerRoleName,
                "Morgan",
                "Manager",
                "604 555 0101");

            await CreateUserAsync(
                userManager,
                "casey.customer@example.com",
                password,
                firstName: "Casey",
                lastName: "Customer",
                phoneNumber: "604 555 0103");

            await CreateUserAsync(
                userManager,
                "admin@example.com",
                password,
                GlobalConstants.AdministratorRoleName,
                "Alex",
                "Admin",
                "604 555 0100");

            await CreateUserAsync(
                userManager,
                "jordan.lee@example.com",
                password,
                firstName: "Jordan",
                lastName: "Lee",
                phoneNumber: "604 555 0104");

            await CreateUserAsync(
                userManager,
                "sam.patel@example.com",
                password,
                firstName: "Sam",
                lastName: "Patel",
                phoneNumber: "604 555 0105");

            await CreateUserAsync(
                userManager,
                "riley.chen@example.com",
                password,
                firstName: "Riley",
                lastName: "Chen",
                phoneNumber: "604 555 0106");

            await CreateUserAsync(
                userManager,
                "taylor.brooks@example.com",
                password,
                firstName: "Taylor",
                lastName: "Brooks",
                phoneNumber: "604 555 0107");
        }

        /// <summary>
        /// Creates a seeded application user if the account does not already exist.
        /// </summary>
        /// <param name="userManager">The ASP.NET Core Identity user manager.</param>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The seeded account password.</param>
        /// <param name="roleName">The optional role assigned to the user.</param>
        /// <param name="firstName">The user's first name.</param>
        /// <param name="lastName">The user's last name.</param>
        /// <param name="phoneNumber">The user's phone number.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string? roleName = null,
            string firstName = "",
            string lastName = "",
            string phoneNumber = "")
        {
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                if (!existingUser.EmailConfirmed)
                {
                    existingUser.EmailConfirmed = true;
                    await userManager.UpdateAsync(existingUser);
                }

                await AddRoleIfMissingAsync(userManager, existingUser, GlobalConstants.CustomerRoleName);

                if (!string.IsNullOrWhiteSpace(roleName))
                {
                    await AddRoleIfMissingAsync(userManager, existingUser, roleName);
                }

                return;
            }

            var user = new ApplicationUser
            {
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                UserName = email,
            };

            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await AddRoleIfMissingAsync(userManager, user, GlobalConstants.CustomerRoleName);

                if (!string.IsNullOrWhiteSpace(roleName))
                {
                    await AddRoleIfMissingAsync(userManager, user, roleName);
                }
            }
        }

        private static async Task AddRoleIfMissingAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string roleName)
        {
            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                await userManager.AddToRoleAsync(user, roleName);
            }
        }
    }
}
