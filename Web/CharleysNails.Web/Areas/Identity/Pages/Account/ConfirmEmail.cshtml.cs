namespace CharleysNails.Web.Areas.Identity.Pages.Account
{
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ConfirmEmailModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [TempData]
        public string StatusMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            var token = EmailLinkCode.Decode(code);
            if (user == null || token == null)
            {
                StatusMessage = EmailLinkCode.InvalidLinkMessage;
                return Page();
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            StatusMessage = result.Succeeded ? "Thank you for confirming your email." : EmailLinkCode.InvalidLinkMessage;
            return Page();
        }
    }
}
