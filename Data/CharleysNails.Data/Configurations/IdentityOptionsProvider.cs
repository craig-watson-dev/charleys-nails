// Data/CharleysNails.Data/Configurations/IdentityOptionsProvider.cs
namespace CharleysNails.Data.Configurations
{
    using System;

    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Configures the application's ASP.NET Core Identity password and sign-in policy.
    /// </summary>
    public static class IdentityOptionsProvider
    {
        /// <summary>
        /// Applies the Identity password and sign-in rules: passwords must contain a digit,
        /// a lowercase letter, an uppercase letter, and a non-alphanumeric character, be at
        /// least eight characters long, and include at least four different characters. Sign-in
        /// requires a confirmed account. Five failed password attempts lock the account for
        /// fifteen minutes.
        /// </summary>
        /// <param name="options">The <see cref="IdentityOptions"/> to configure.</param>
        public static void GetIdentityOptions(IdentityOptions options)
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 4;
            options.SignIn.RequireConfirmedAccount = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            // AddDefaultIdentity limits key columns to 128 characters, but the migrations were
            // created without that limit. EF refuses to migrate while the two disagree.
            options.Stores.MaxLengthForKeys = 0;
        }
    }
}
