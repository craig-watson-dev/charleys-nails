namespace CharleysNails.Web.Areas.Identity.Pages.Account.Manage
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.Encodings.Web;
    using System.Text.Json;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Web.ViewModels.Appointments;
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
        private readonly IAppointmentsService _appointments;
        private readonly ISystemClock _clock;
        private readonly ILogger<DownloadPersonalDataModel> _logger;

        public DownloadPersonalDataModel(
            UserManager<ApplicationUser> userManager,
            IAppointmentsService appointments,
            ISystemClock clock,
            ILogger<DownloadPersonalDataModel> logger)
        {
            _userManager = userManager;
            _appointments = appointments;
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

            var appointments = await _appointments.GetExportByUserAsync(user.Id);
            var date = _clock.NowFakeUtc().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return File(
                JsonSerializer.SerializeToUtf8Bytes(GetPersonalData(user, appointments), JsonOptions),
                "application/json",
                $"CharleysNails-PersonalData-{date}.json");
        }

        // Every [PersonalData] property of the user except the internal Id (a test checks that
        // none is missing), then their bookings and reviews. Values not given are null.
        private static Dictionary<string, object?> GetPersonalData(
            ApplicationUser user,
            IReadOnlyList<AppointmentExportViewModel> appointments) => new()
        {
            ["First name"] = user.FirstName,
            ["Last name"] = user.LastName,
            ["Username"] = user.UserName,
            ["Email"] = user.Email,
            ["Email confirmed"] = YesOrNo(user.EmailConfirmed),
            ["Phone number"] = user.PhoneNumber,
            ["Phone number confirmed"] = YesOrNo(user.PhoneNumberConfirmed),
            ["Two-factor enabled"] = YesOrNo(user.TwoFactorEnabled),
            ["Appointments"] = appointments.Select(x => new Dictionary<string, string?>
            {
                ["Date"] = FormatDate(x.ScheduledFor),
                ["Service"] = x.ServiceName,
                ["Nail art"] = YesOrNo(x.HasNailArt),
                ["Price"] = x.PriceAtBooking.ToString("$0.00", CultureInfo.InvariantCulture),
                ["Status"] = x.StatusName,
            }),
            ["Reviews"] = appointments.Where(x => x.RatingValue != null).Select(x => new Dictionary<string, string?>
            {
                ["Service"] = x.ServiceName,
                ["Appointment date"] = FormatDate(x.ScheduledFor),
                ["Rating"] = $"{x.RatingValue} out of 5",
                ["Review"] = x.ReviewText,
            }),
        };

        private static string FormatDate(DateTimeOffset date)
            => date.ToString("MMMM d, yyyy, h:mm tt", CultureInfo.InvariantCulture);

        private static string YesOrNo(bool value) => value ? "Yes" : "No";
    }
}
