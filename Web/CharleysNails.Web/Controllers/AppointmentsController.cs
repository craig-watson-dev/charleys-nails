//namespace CharleysNails.Web.Controllers
//{
//    using System;
//    using System.Globalization;
//    using System.Linq;
//    using System.Threading.Tasks;

//    using CharleysNails.Data.Common;
//    using CharleysNails.Data.Models;
//    using CharleysNails.Services.Data.Appointments;
//    using CharleysNails.Services.Data.Availability;
//    using CharleysNails.Services.Data.Salons;
//    using CharleysNails.Services.Data.SalonServicesServices;
//    using CharleysNails.Services.Data.Time;
//    using CharleysNails.Services.Messaging;
//    using CharleysNails.Web.ViewModels.Appointments;
//    using Microsoft.AspNetCore.Authorization;
//    using Microsoft.AspNetCore.Identity;
//    using Microsoft.AspNetCore.Mvc;
//    using Microsoft.Extensions.Configuration;
//    using Microsoft.Extensions.Logging;

//    /// <summary>
//    /// Handles appointment booking, cancellation, and rating for authenticated users.
//    /// </summary>
//    [Authorize]
//    public class AppointmentsController : BaseController
//    {
//        private readonly UserManager<ApplicationUser> userManager;
//        private readonly ISalonsService salonsService;
//        private readonly IAppointmentsService appointmentsService;
//        private readonly ISalonServicesService salonServicesService;
//        private readonly IAvailabilityService availabilityService;
//        private readonly IEmailService emailService;
//        private readonly ILogger<AppointmentsController> logger;
//        private readonly IConfiguration configuration;

//        /// <summary>
//        /// Initializes a new instance of <see cref="AppointmentsController"/>.
//        /// </summary>
//        /// <param name="userManager">Manages user identity operations.</param>
//        /// <param name="appointmentsService">Service for appointment data operations.</param>
//        /// <param name="salonServicesService">Service for salon-service availability checks.</param>
//        /// <param name="salonsService">Service for rating salons.</param>
//        /// <param name="availabilityService">Service for computing available appointment slots.</param>
//        /// <param name="emailService">Service for sending transactional emails.</param>
//        /// <param name="logger">Logger for this controller.</param>
//        public AppointmentsController(
//            UserManager<ApplicationUser> userManager,
//            IAppointmentsService appointmentsService,
//            ISalonServicesService salonServicesService,
//            ISalonsService salonsService,
//            IAvailabilityService availabilityService,
//            IEmailService emailService,
//            ILogger<AppointmentsController> logger,
//            IConfiguration configuration)
//        {
//            this.userManager = userManager;
//            this.appointmentsService = appointmentsService;
//            this.salonServicesService = salonServicesService;
//            this.salonsService = salonsService;
//            this.availabilityService = availabilityService;
//            this.emailService = emailService;
//            this.logger = logger;
//            this.configuration = configuration;
//        }

//        /// <summary>
//        /// Displays the current user's upcoming appointments.
//        /// Only accessible to customers (not Admins or Managers).
//        /// </summary>
//        public async Task<IActionResult> Index()
//        {
//            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName) ||
//                this.User.IsInRole(GlobalConstants.SalonManagerRoleName))
//            {
//                return this.RedirectToAction("Index", "Home");
//            }

//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            var appointments = await this.appointmentsService.GetUpcomingByUserAsync(userId);

//            var confirmed = appointments.FirstOrDefault(a => a.Confirmed == true);
//            string mapEmbedSrc = null;
//            if (confirmed != null)
//            {
//                var key = this.configuration["GoogleMaps:EmbedApiKey"];
//                var query = Uri.EscapeDataString($"{confirmed.SalonAddress}, {confirmed.SalonCityName}");
//                mapEmbedSrc = $"https://www.google.com/maps/embed/v1/place?key={key}&q={query}";
//            }

//            var viewModel = new AppointmentsListViewModel
//            {
//                Appointments = appointments.ToList(),
//                HasConfirmedUpcoming = confirmed != null,
//                MapEmbedSrc = mapEmbedSrc,
//            };
//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Displays the appointment booking form for a specific salon and service.
//        /// Returns an unavailable-service view if the service is not offered at that salon.
//        /// </summary>
//        /// <param name="salonId">The id of the salon.</param>
//        /// <param name="serviceId">The id of the service.</param>
//        public async Task<IActionResult> MakeAnAppointment(string salonId, int serviceId)
//        {
//            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName) ||
//                this.User.IsInRole(GlobalConstants.SalonManagerRoleName))
//            {
//                return this.RedirectToAction("Index", "Home");
//            }

//            var salonService = await this.salonServicesService.GetByIdAsync(salonId, serviceId);
//            if (salonService == null || !salonService.Available)
//            {
//                return this.View("UnavailableService");
//            }

//            var viewModel = new AppointmentInputModel
//            {
//                SalonId = salonId,
//                ServiceId = serviceId,
//            };
//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Gets available appointment slots for the selected date and service.
//        /// </summary>
//        /// <param name="date">Requested appointment date.</param>
//        /// <param name="serviceId">Selected service id.</param>
//        /// <param name="hasNailArt">
//        /// When true, includes the nail art add-on in the appointment duration.
//        /// </param>
//        [HttpGet]
//        public async Task<IActionResult> AvailableSlots(DateOnly date, int serviceId, bool hasNailArt = false)
//        {
//            var slots = await this.availabilityService.GetAvailableSlotsAsync(date, serviceId, hasNailArt);
//            var result = slots.Select(s => new
//            {
//                display = s.ToString("h:mm tt", CultureInfo.InvariantCulture),
//                value = s.ToString("h:mmtt", CultureInfo.InvariantCulture),
//            });
//            return this.Json(result);
//        }

//        /// <summary>
//        /// Processes the appointment booking form submission. Redirects back on invalid input,
//        /// date parse failure, a past slot, or a slot that is no longer available.
//        /// </summary>
//        /// <param name="input">The submitted appointment booking data.</param>
//        [HttpPost]
//        public async Task<IActionResult> MakeAnAppointment(AppointmentInputModel input)
//        {
//            if (!this.ModelState.IsValid)
//            {
//                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
//            }

//            DateTimeOffset dateTime;
//            try
//            {
//                dateTime = DateTimeOffset.Parse($"{input.Date} {input.Time}");
//            }
//            catch (System.Exception)
//            {
//                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
//            }

//            if (dateTime < PacificClock.NowFakeUtc())
//            {
//                this.TempData["BookingError"] = "That time has already passed. Please pick a future slot.";
//                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
//            }

//            var requestDate = DateOnly.FromDateTime(dateTime.UtcDateTime);
//            var availableList = await this.availabilityService.GetAvailableSlotsAsync(requestDate, input.ServiceId, input.HasNailArt);
//            if (!availableList.Any(s => s == dateTime))
//            {
//                this.TempData["BookingError"] = "That time is no longer available. Please choose a different slot.";
//                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
//            }

//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            var id = await this.appointmentsService.AddAsync(userId, input.SalonId, input.ServiceId, dateTime, input.HasNailArt);

//            var confirmation = await this.appointmentsService.GetByIdAsync(id);
//            try
//            {
//                await this.emailService.SendBookingConfirmationAsync(confirmation, user.FirstName);
//            }
//            catch (Exception ex)
//            {
//                this.logger.LogError(ex, "Booking confirmation email failed for appointment {Id}", id);
//            }

//            return this.RedirectToAction("BookingConfirmed", new { id });
//        }

//        /// <summary>
//        /// Displays the cancellation confirmation page for an appointment.
//        /// Only the appointment's owner may access this page.
//        /// </summary>
//        /// <param name="id">The appointment id.</param>
//        [HttpGet]
//        public async Task<IActionResult> CancelAppointment(string id)
//        {
//            var viewModel = await this.appointmentsService.GetByIdAsync(id);

//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Soft-deletes the given appointment and redirects to the appointments list.
//        /// Only the appointment's owner may delete it.
//        /// </summary>
//        /// <param name="id">The appointment id.</param>
//        [HttpPost]
//        public async Task<IActionResult> DeleteAppointment(string id)
//        {
//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
//            {
//                return new StatusCodeResult(404);
//            }

//            await this.appointmentsService.DeleteAsync(id);

//            return this.RedirectToAction("Index");
//        }

//        /// <summary>
//        /// Displays the read-only booking confirmation page after a successful booking.
//        /// Only the appointment's owner may access this page.
//        /// </summary>
//        /// <param name="id">The appointment id.</param>
//        [HttpGet]
//        public async Task<IActionResult> BookingConfirmed(string id)
//        {
//            var viewModel = await this.appointmentsService.GetByIdAsync(id);

//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Displays the rating page for a past appointment.
//        /// Only the appointment's owner may access this page.
//        /// </summary>
//        /// <param name="id">The appointment id.</param>
//        public async Task<IActionResult> RatePastAppointment(string id)
//        {
//            var viewModel = await this.appointmentsService.GetByIdAsRatingAsync(id);

//            if (viewModel == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
//            var userId = await this.userManager.GetUserIdAsync(user);

//            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
//            {
//                return new StatusCodeResult(404);
//            }

//            return this.View(viewModel);
//        }

//        /// <summary>
//        /// Processes a salon rating submission from a past appointment. Redirects back if the model is invalid or already rated.
//        /// </summary>
//        /// <param name="rating">The submitted rating data.</param>
//        [HttpPost]
//        public async Task<IActionResult> RateSalon(AppointmentRatingViewModel rating)
//        {
//            if (!this.ModelState.IsValid)
//            {
//                return this.RedirectToAction("RatePastAppointment", new { id = rating.Id });
//            }

//            var appointment = await this.appointmentsService.GetByIdAsRatingAsync(rating.Id);

//            if (appointment == null || !await this.appointmentsService.IsOwnedByAsync(rating.Id, this.userManager.GetUserId(this.User)))
//            {
//                return this.Forbid();
//            }

//            if (appointment.IsSalonRatedByTheUser == true)
//            {
//                return this.RedirectToAction("RatePastAppointment", new { id = rating.Id });
//            }

//            await this.appointmentsService.RateAppointmentAsync(appointment.Id);
//            await this.salonsService.RateSalonAsync(appointment.SalonId, rating.RateValue);

//            return this.RedirectToAction("Details", "Salons", new { id = appointment.SalonId });
//        }
//    }
//}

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
            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            if (ratingValue < 1 || ratingValue > 5)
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
