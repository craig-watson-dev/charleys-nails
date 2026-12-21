namespace CharleysNails.Web.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Public-facing controller showing the signed-in customer their own appointments.
    /// </summary>
    [Authorize]
    public class AppointmentsController : BaseController
    {
        private readonly IAppointmentsService appointmentsService;
        private readonly UserManager<ApplicationUser> userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentsController"/> class.
        /// </summary>
        /// <param name="appointmentsService">Service for appointment data operations.</param>
        /// <param name="userManager">Manages user identity operations.</param>
        public AppointmentsController(
            IAppointmentsService appointmentsService,
            UserManager<ApplicationUser> userManager)
        {
            this.appointmentsService = appointmentsService;
            this.userManager = userManager;
        }

        /// <summary>
        /// Displays the current customer's own appointments. Staff are redirected home.
        /// </summary>
        /// <returns>The appointments list view for the signed-in customer.</returns>
        public async Task<IActionResult> Index()
        {
            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName) ||
                this.User.IsInRole(GlobalConstants.SalonManagerRoleName))
            {
                return this.RedirectToAction("Index", "Home");
            }

            var userId = this.userManager.GetUserId(this.User);
            if (userId == null)
            {
                return this.Challenge();
            }

            var appointments = await this.appointmentsService.GetAllByUserAsync(userId);

            var viewModel = new AppointmentsListViewModel
            {
                Appointments = appointments.ToList(),
            };

            this.ViewData["ShowEmailFilter"] = false;
            this.ViewData["ShowClientColumn"] = false;
            this.ViewData["DetailsUrlPrefix"] = "/Appointments/Details/";
            return this.View(viewModel);
        }

        /// <summary>
        /// Displays the read-only details for one of the customer's own appointments.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <returns>The details view, or 404 if the appointment is not owned by the user.</returns>
        public async Task<IActionResult> Details(int id)
        {
            var userId = this.userManager.GetUserId(this.User);
            if (userId == null)
            {
                return this.Challenge();
            }

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            var model = await this.appointmentsService.GetDetailsByIdAsync(id);
            if (model == null)
            {
                return new StatusCodeResult(404);
            }

            // Customers cannot change status; clear the staff-only transition list.
            model.AvailableStatuses = new List<string>();

            this.ViewData["ShowClientColumn"] = false;
            this.ViewData["RowClickable"] = false;
            return this.View(model);
        }

        /// <summary>
        /// Returns the detail tile partial for one of the customer's appointments, used to
        /// swap the top tile in place from the Customer History table without a reload.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <returns>The tile partial, or 404 if the appointment is not owned by the user.</returns>
        [HttpGet]
        public async Task<IActionResult> DetailsPanel(int id)
        {
            var userId = this.userManager.GetUserId(this.User);
            if (userId == null)
            {
                return this.Challenge();
            }

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            var model = await this.appointmentsService.GetDetailsByIdAsync(id);
            if (model == null)
            {
                return new StatusCodeResult(404);
            }

            model.AvailableStatuses = new List<string>();
            this.ViewData["ShowPassedNote"] = false;
            this.ViewData["BackUrl"] = "/Appointments";
            return this.PartialView("_AppointmentDetailsTile", model);
        }

        /// <summary>
        /// Returns the customer's own appointment history as the shared table widget partial.
        /// Verifies the requested appointment belongs to the signed-in customer.
        /// </summary>
        /// <param name="appointmentId">An appointment owned by the customer, used to resolve them.</param>
        /// <returns>The history table partial, or 404 if not owned by the user.</returns>
        [HttpGet]
        public async Task<IActionResult> CustomerHistory(int appointmentId)
        {
            var userId = this.userManager.GetUserId(this.User);
            var ownerId = await this.appointmentsService.GetOwnerUserIdAsync(appointmentId);
            if (ownerId == null || ownerId != userId)
            {
                return new StatusCodeResult(404);
            }

            var appointments = await this.appointmentsService.GetAllByUserAsync(ownerId);
            var model = new AppointmentsListViewModel { Appointments = appointments };
            this.ViewData["ShowClientColumn"] = false;
            return this.PartialView("_AppointmentsTableWidget", model);
        }

        /// <summary>
        /// Records the customer's rating and optional review for a completed appointment.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <param name="ratingValue">The star rating (1-5).</param>
        /// <param name="reviewText">The optional written review.</param>
        /// <returns>JSON indicating success, 404 if not owned, or 400 if not rateable.</returns>
        [HttpPost]
        public async Task<IActionResult> SubmitRating(int id, int ratingValue, string? reviewText)
        {
            var userId = this.userManager.GetUserId(this.User);
            if (userId == null)
            {
                return this.Challenge();
            }

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            if (ratingValue < 1 || ratingValue > 5)
            {
                return new StatusCodeResult(400);
            }

            if (reviewText != null && reviewText.Length > GlobalConstants.DataValidations.ReviewTextMaxLength)
            {
                return new StatusCodeResult(400);
            }

            var model = await this.appointmentsService.GetDetailsByIdAsync(id);
            if (model == null)
            {
                return new StatusCodeResult(404);
            }

            if (model.AppointmentStatusName != GlobalConstants.AppointmentStatuses.Completed)
            {
                return new StatusCodeResult(400);
            }

            await this.appointmentsService.RateAppointmentAsync(id, ratingValue, reviewText);
            return this.Json(new { success = true });
        }
    }
}
