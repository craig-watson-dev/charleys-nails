// Data/CharleysNails.Data/Seeding/AccountsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Security.Cryptography;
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
        private readonly bool demoMode;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountsSeeder"/> class.
        /// </summary>
        /// <param name="demoMode">
        /// Whether the site is a public demo. Adds the Demo Admin account, gives the owner's
        /// administrator account its own password, and keeps passwords in step with configuration.
        /// </param>
        public AccountsSeeder(bool demoMode = false)
        {
            this.demoMode = demoMode;
        }

        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var password = configuration["SeedAccounts:Password"]
                ?? throw new InvalidOperationException(
                    "SeedAccounts:Password is not configured.");

            if (!this.demoMode)
            {
                foreach (var account in SeedAccounts.Standard)
                {
                    await CreateUserAsync(userManager, account, password);
                }

                return;
            }

            foreach (var account in SeedAccounts.Demo)
            {
                var user = await CreateUserAsync(userManager, account, password);
                await MatchPasswordAsync(userManager, user, password);
            }

            // The shared password is public in demo mode, so the owner's account never uses it.
            var adminPassword = configuration["SeedAccounts:AdminPassword"];
            var hasAdminPassword = !string.IsNullOrWhiteSpace(adminPassword);
            var admin = await CreateUserAsync(
                userManager,
                SeedAccounts.Standard.Single(x => x.Email == SeedAccounts.AdminEmail),
                hasAdminPassword ? adminPassword! : CreateRandomPassword());

            if (hasAdminPassword)
            {
                await MatchPasswordAsync(userManager, admin, adminPassword!);
            }
        }

        /// <summary>
        /// Creates a seeded application user if the account does not already exist.
        /// </summary>
        /// <param name="userManager">The ASP.NET Core Identity user manager.</param>
        /// <param name="account">The account to create.</param>
        /// <param name="password">The seeded account password.</param>
        /// <returns>The new or existing user.</returns>
        private static async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            SeedAccount account,
            string password)
        {
            var user = await userManager.FindByEmailAsync(account.Email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    Email = account.Email,
                    EmailConfirmed = true,
                    FirstName = account.FirstName,
                    LastName = account.LastName,
                    PhoneNumber = account.PhoneNumber,
                    UserName = account.Email,
                };

                ThrowIfFailed(await userManager.CreateAsync(user, password), account.Email);
            }
            else if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await userManager.UpdateAsync(user);
            }

            await AddRoleIfMissingAsync(userManager, user, GlobalConstants.CustomerRoleName);

            if (account.RoleName != null)
            {
                await AddRoleIfMissingAsync(userManager, user, account.RoleName);
            }

            return user;
        }

        /// <summary>
        /// Resets the stored password when configuration has changed since the account was seeded.
        /// Sets the hash directly because demo mode blocks the usual password methods.
        /// </summary>
        /// <param name="userManager">The ASP.NET Core Identity user manager.</param>
        /// <param name="user">The seeded user.</param>
        /// <param name="password">The configured password.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private static async Task MatchPasswordAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string password)
        {
            if (await userManager.CheckPasswordAsync(user, password))
            {
                return;
            }

            foreach (var validator in userManager.PasswordValidators)
            {
                ThrowIfFailed(await validator.ValidateAsync(userManager, user, password), user.Email);
            }

            user.PasswordHash = userManager.PasswordHasher.HashPassword(user, password);
            ThrowIfFailed(await userManager.UpdateSecurityStampAsync(user), user.Email);
        }

        // 256 random bits; the suffix satisfies the password policy's character classes.
        private static string CreateRandomPassword()
            => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)) + "aA1!";

        private static void ThrowIfFailed(IdentityResult result, string? email)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"AccountsSeeder: could not set up {email}. " +
                    string.Join(" ", result.Errors.Select(e => e.Description)));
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
