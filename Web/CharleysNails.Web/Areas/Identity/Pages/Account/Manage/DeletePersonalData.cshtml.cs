namespace CharleysNails.Web.Areas.Identity.Pages.Account.Manage
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Time;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    public class DeletePersonalDataModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly ISystemClock _clock;
        private readonly ILogger<DeletePersonalDataModel> _logger;

        public DeletePersonalDataModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext dbContext,
            ISystemClock clock,
            ILogger<DeletePersonalDataModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _dbContext = dbContext;
            _clock = clock;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        }

        public bool RequirePassword { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);
            if (RequirePassword)
            {
                if (!await _userManager.CheckPasswordAsync(user, Input.Password))
                {
                    ModelState.AddModelError(string.Empty, "Incorrect password.");
                    return Page();
                }
            }

            // The roles page does not let administrators remove their own Administrator role, so
            // the site always keeps one. Closing the account must not be a way around that.
            if (await _userManager.IsInRoleAsync(user, GlobalConstants.AdministratorRoleName))
            {
                ModelState.AddModelError(string.Empty, "Administrators cannot close their own account. Ask another administrator to remove your Administrator role first.");
                return Page();
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var result = await CloseAccountAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Unexpected error occurred deleting user with ID '{userId}'.");
            }

            await _signInManager.SignOutAsync();

            _logger.LogInformation("User with ID '{UserId}' deleted themselves.", userId);

            return Redirect("~/");
        }

        // Appointments, ratings and blog posts point at the user row, so the database refuses to
        // delete it. Strip everything that identifies the person and soft-delete the row instead.
        private async Task<IdentityResult> CloseAccountAsync(ApplicationUser user)
        {
            await CancelUpcomingAppointmentsAsync(user.Id);

            _dbContext.UserRoles.RemoveRange(await _dbContext.UserRoles.Where(x => x.UserId == user.Id).ToListAsync());
            _dbContext.UserClaims.RemoveRange(await _dbContext.UserClaims.Where(x => x.UserId == user.Id).ToListAsync());
            _dbContext.UserLogins.RemoveRange(await _dbContext.UserLogins.Where(x => x.UserId == user.Id).ToListAsync());
            _dbContext.UserTokens.RemoveRange(await _dbContext.UserTokens.Where(x => x.UserId == user.Id).ToListAsync());

            user.UserName = "deleted-" + user.Id;
            user.Email = null;
            user.EmailConfirmed = false;
            user.PhoneNumber = null;
            user.PhoneNumberConfirmed = false;
            user.PasswordHash = null;
            user.TwoFactorEnabled = false;
            user.FirstName = "Deleted user";
            user.LastName = string.Empty;
            user.IsDeleted = true;
            user.DeletedOn = DateTime.UtcNow;

            // Saves all of the above in one transaction, and signs out the user's other sessions.
            return await _userManager.UpdateSecurityStampAsync(user);
        }

        // Nobody can be contacted about these any more, so free their slots. Appointments that have
        // already started are history and keep their status. The caller saves the changes.
        private async Task CancelUpcomingAppointmentsAsync(string userId)
        {
            var now = _clock.NowFakeUtc();
            var upcoming = await _dbContext.Appointments
                .Where(x => x.UserId == userId &&
                    x.ScheduledFor > now &&
                    (x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.Pending ||
                     x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.Confirmed))
                .ToListAsync();

            if (upcoming.Count == 0)
            {
                return;
            }

            var cancelledStatusId = await _dbContext.AppointmentStatuses
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Cancelled)
                .Select(x => x.Id)
                .SingleAsync();

            foreach (var appointment in upcoming)
            {
                appointment.AppointmentStatusId = cancelledStatusId;
            }
        }
    }
}
