// Web/CharleysNails.Web/Demo/DemoUserManager.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    /// <summary>
    /// The user manager used in demo mode. Refuses changes that would stop other visitors
    /// signing in to a shared demo account, whichever page they come from. The owner's
    /// administrator account is not affected.
    /// </summary>
    public class DemoUserManager : UserManager<ApplicationUser>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DemoUserManager"/> class.
        /// </summary>
        /// <param name="store">The user store.</param>
        /// <param name="optionsAccessor">The Identity options.</param>
        /// <param name="passwordHasher">The password hasher.</param>
        /// <param name="userValidators">The user validators.</param>
        /// <param name="passwordValidators">The password validators.</param>
        /// <param name="keyNormalizer">The key normalizer.</param>
        /// <param name="errors">The error describer.</param>
        /// <param name="services">The service provider.</param>
        /// <param name="logger">The logger.</param>
        public DemoUserManager(
            IUserStore<ApplicationUser> store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<ApplicationUser> passwordHasher,
            IEnumerable<IUserValidator<ApplicationUser>> userValidators,
            IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services,
            ILogger<UserManager<ApplicationUser>> logger)
            : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
        {
        }

        /// <inheritdoc/>
        public override Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword)
            => UnlessDemo(user, () => base.ChangePasswordAsync(user, currentPassword, newPassword));

        /// <inheritdoc/>
        public override Task<IdentityResult> AddPasswordAsync(ApplicationUser user, string password)
            => UnlessDemo(user, () => base.AddPasswordAsync(user, password));

        /// <inheritdoc/>
        public override Task<IdentityResult> RemovePasswordAsync(ApplicationUser user)
            => UnlessDemo(user, () => base.RemovePasswordAsync(user));

        /// <inheritdoc/>
        public override Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword)
            => UnlessDemo(user, () => base.ResetPasswordAsync(user, token, newPassword));

        /// <inheritdoc/>
        public override Task<IdentityResult> SetEmailAsync(ApplicationUser user, string? email)
            => UnlessDemo(user, () => base.SetEmailAsync(user, email));

        /// <inheritdoc/>
        public override Task<IdentityResult> ChangeEmailAsync(ApplicationUser user, string newEmail, string token)
            => UnlessDemo(user, () => base.ChangeEmailAsync(user, newEmail, token));

        /// <inheritdoc/>
        public override Task<IdentityResult> SetUserNameAsync(ApplicationUser user, string? userName)
            => UnlessDemo(user, () => base.SetUserNameAsync(user, userName));

        /// <inheritdoc/>
        public override Task<IdentityResult> SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled)
            => UnlessDemo(user, () => base.SetTwoFactorEnabledAsync(user, enabled));

        /// <inheritdoc/>
        public override Task<IdentityResult> DeleteAsync(ApplicationUser user)
            => UnlessDemo(user, () => base.DeleteAsync(user));

        /// <summary>
        /// Does not count failed sign-ins on demo accounts. Their password is public, so lockout
        /// protects nothing and would let one visitor lock everybody out.
        /// </summary>
        /// <param name="user">The user whose sign-in failed.</param>
        /// <returns>The result of the operation.</returns>
        public override Task<IdentityResult> AccessFailedAsync(ApplicationUser user)
            => SeedAccounts.IsDemoAccount(user.Email)
                ? Task.FromResult(IdentityResult.Success)
                : base.AccessFailedAsync(user);

        private static Task<IdentityResult> UnlessDemo(ApplicationUser user, Func<Task<IdentityResult>> action)
            => SeedAccounts.IsDemoAccount(user.Email)
                ? Task.FromResult(IdentityResult.Failed(new IdentityError
                {
                    Code = "DemoAccount",
                    Description = DemoOptions.BlockedMessage,
                }))
                : action();
    }
}
