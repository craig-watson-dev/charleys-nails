// Data/CharleysNails.Data/Configurations/IdentityOptionsProvider.cs
namespace CharleysNails.Data.Configurations
{
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Configures the application's ASP.NET Core Identity password and sign-in policy.
    /// </summary>
    public static class IdentityOptionsProvider
    {
        /// <summary>
        /// Applies the Identity password and sign-in rules: passwords must contain a digit,
        /// a lowercase letter, an uppercase letter, and a non-alphanumeric character, be at
        /// least eight characters long, and include at least one unique character. Sign-in
        /// requires a confirmed account.
        /// </summary>
        /// <param name="options">The <see cref="IdentityOptions"/> to configure.</param>
        public static void GetIdentityOptions(IdentityOptions options)
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 1;
            options.SignIn.RequireConfirmedAccount = true;
        }
    }
}
