namespace CharleysNails.Web.Areas.Identity.Pages.Account.Manage
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text.Encodings.Web;
    using System.Text.Json;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Time;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.Extensions.Logging;

    public class DownloadPersonalDataModel : PageModel
    {
        // The file is a download, never part of a page, so characters such as the + in an email
        // address do not need escaping for HTML.
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
        };

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISystemClock _clock;
        private readonly ILogger<DownloadPersonalDataModel> _logger;

        public DownloadPersonalDataModel(
            UserManager<ApplicationUser> userManager,
            ISystemClock clock,
            ILogger<DownloadPersonalDataModel> logger)
        {
            _userManager = userManager;
            _clock = clock;
            _logger = logger;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            _logger.LogInformation("User with ID '{UserId}' asked for their personal data.", _userManager.GetUserId(User));

            var date = _clock.NowFakeUtc().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return File(
                JsonSerializer.SerializeToUtf8Bytes(GetPersonalData(user), JsonOptions),
                "application/json",
                $"CharleysNails-PersonalData-{date}.json");
        }

        // Every [PersonalData] property of the user except the internal Id; a test checks that
        // none is missing. Values the user has not given are null.
        private static Dictionary<string, string?> GetPersonalData(ApplicationUser user) => new()
        {
            ["Username"] = user.UserName,
            ["Email"] = user.Email,
            ["Email confirmed"] = YesOrNo(user.EmailConfirmed),
            ["Phone number"] = user.PhoneNumber,
            ["Phone number confirmed"] = YesOrNo(user.PhoneNumberConfirmed),
            ["Two-factor enabled"] = YesOrNo(user.TwoFactorEnabled),
        };

        private static string YesOrNo(bool value) => value ? "Yes" : "No";
    }
}
