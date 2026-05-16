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
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.SignIn.RequireConfirmedAccount = true;
        }
    }
}
