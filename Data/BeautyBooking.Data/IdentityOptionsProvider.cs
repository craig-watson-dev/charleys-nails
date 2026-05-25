namespace BeautyBooking.Data
{
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Configures relaxed ASP.NET Core Identity password requirements suitable for development and demo use.
    /// </summary>
    public static class IdentityOptionsProvider
    {
        /// <summary>
        /// Applies password policy options: no digit, case, or special-character requirements; minimum length of 6.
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
        }
    }
}
