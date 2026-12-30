namespace CharleysNails.Web.Areas.Identity.Pages.Account
{
    using System;
    using System.Text;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.UI.Services;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.AspNetCore.WebUtilities;
    using Microsoft.Extensions.Hosting;

    [AllowAnonymous]
    public class RegisterConfirmationModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _sender;
        private readonly IWebHostEnvironment _environment;

        public RegisterConfirmationModel(
            UserManager<ApplicationUser> userManager,
            IEmailSender sender,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _sender = sender;
            _environment = environment;
        }

        public string Email { get; set; } = string.Empty;

        public bool DisplayConfirmAccountLink { get; set; }

        public string EmailConfirmationUrl { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string email, string? returnUrl = null)
        {
            if (email == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"Unable to load user with email '{email}'.");
            }

            Email = email;
            DisplayConfirmAccountLink = _environment.IsDevelopment();
            if (DisplayConfirmAccountLink)
            {
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                EmailConfirmationUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code, returnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null },
                    protocol: Request.Scheme)
                    ?? throw new InvalidOperationException("Could not generate the email confirmation link.");
            }

            return Page();
        }
    }
}
