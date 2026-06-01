namespace BeautyBooking.Web.Controllers
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Services.Data.Availability;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.Data.Time;
    using BeautyBooking.Services.DateTimeParser;
    using BeautyBooking.Services.Messaging;
    using BeautyBooking.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Handles appointment booking, cancellation, and rating for authenticated users.
    /// </summary>
    [Authorize]
    public class AppointmentsController : BaseController
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IDateTimeParserService dateTimeParserService;
        private readonly ISalonsService salonsService;
        private readonly IAppointmentsService appointmentsService;
        private readonly ISalonServicesService salonServicesService;
        private readonly IAvailabilityService availabilityService;
        private readonly IEmailService emailService;
        private readonly ILogger<AppointmentsController> logger;
        private readonly IConfiguration configuration;

        /// <summary>
        /// Initializes a new instance of <see cref="AppointmentsController"/>.
        /// </summary>
        /// <param name="userManager">Manages user identity operations.</param>
        /// <param name="appointmentsService">Service for appointment data operations.</param>
        /// <param name="salonServicesService">Service for salon-service availability checks.</param>
        /// <param name="dateTimeParserService">Service for parsing date and time strings.</param>
        /// <param name="salonsService">Service for rating salons.</param>
        /// <param name="availabilityService">Service for computing available appointment slots.</param>
        /// <param name="emailService">Service for sending transactional emails.</param>
        /// <param name="logger">Logger for this controller.</param>
        public AppointmentsController(
            UserManager<ApplicationUser> userManager,
            IAppointmentsService appointmentsService,
            ISalonServicesService salonServicesService,
            IDateTimeParserService dateTimeParserService,
            ISalonsService salonsService,
            IAvailabilityService availabilityService,
            IEmailService emailService,
            ILogger<AppointmentsController> logger,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.appointmentsService = appointmentsService;
            this.salonServicesService = salonServicesService;
            this.dateTimeParserService = dateTimeParserService;
            this.salonsService = salonsService;
            this.availabilityService = availabilityService;
            this.emailService = emailService;
            this.logger = logger;
            this.configuration = configuration;
        }

        /// <summary>
        /// Displays the current user's upcoming appointments.
        /// Only accessible to customers (not Admins or Managers).
        /// </summary>
        public async Task<IActionResult> Index()
        {
            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName) ||
                this.User.IsInRole(GlobalConstants.SalonManagerRoleName))
            {
                return this.RedirectToAction("Index", "Home");
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            var appointments = await this.appointmentsService.GetUpcomingByUserAsync(userId);

            var confirmed = appointments.FirstOrDefault(a => a.Confirmed == true);
            string mapEmbedSrc = null;
            if (confirmed != null)
            {
                var key = this.configuration["GoogleMaps:EmbedApiKey"];
                var query = Uri.EscapeDataString($"{confirmed.SalonAddress}, {confirmed.SalonCityName}");
                mapEmbedSrc = $"https://www.google.com/maps/embed/v1/place?key={key}&q={query}";
            }

            var viewModel = new AppointmentsListViewModel
            {
                Appointments = appointments,
                HasConfirmedUpcoming = confirmed != null,
                MapEmbedSrc = mapEmbedSrc,
            };
            return this.View(viewModel);
        }

        /// <summary>
        /// Displays the appointment booking form for a specific salon and service.
        /// Returns an unavailable-service view if the service is not offered at that salon.
        /// </summary>
        /// <param name="salonId">The id of the salon.</param>
        /// <param name="serviceId">The id of the service.</param>
        public async Task<IActionResult> MakeAnAppointment(string salonId, int serviceId)
        {
            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName) ||
                this.User.IsInRole(GlobalConstants.SalonManagerRoleName))
            {
                return this.RedirectToAction("Index", "Home");
            }

            var salonService = await this.salonServicesService.GetByIdAsync(salonId, serviceId);
            if (salonService == null || !salonService.Available)
            {
                return this.View("UnavailableService");
            }

            var viewModel = new AppointmentInputModel
            {
                SalonId = salonId,
                ServiceId = serviceId,
            };
            return this.View(viewModel);
        }

        /// <summary>
        /// Returns available appointment start times for a given date and service as JSON.
        /// Each element has a <c>display</c> label ("4:00 PM") and a <c>value</c> string ("4:00PM")
        /// that round-trips through <see cref="ValidateTimeStringAttribute"/> and
        /// <see cref="IDateTimeParserService.ConvertStrings"/> without loss.
        /// </summary>
        /// <param name="date">The calendar date in yyyy-MM-dd format.</param>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="hasNailArt">When true, includes the 30-minute nail art add-on in duration.</param>
        [HttpGet]
        public async Task<IActionResult> AvailableSlots(DateOnly date, int serviceId, bool hasNailArt = false)
        {
            var slots = await this.availabilityService.GetAvailableSlotsAsync(date, serviceId, hasNailArt);
            var result = slots.Select(s => new
            {
                display = s.ToString("h:mm tt", CultureInfo.InvariantCulture),
                value = s.ToString("h:mmtt", CultureInfo.InvariantCulture),
            });
            return this.Json(result);
        }

        /// <summary>
        /// Processes the appointment booking form submission. Redirects back on invalid input,
        /// date parse failure, a past slot, or a slot that is no longer available.
        /// </summary>
        /// <param name="input">The submitted appointment booking data.</param>
        [HttpPost]
        public async Task<IActionResult> MakeAnAppointment(AppointmentInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            DateTimeOffset dateTime;
            try
            {
                dateTime = this.dateTimeParserService.ConvertStrings(input.Date, input.Time);
            }
            catch (System.Exception)
            {
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            if (dateTime < PacificClock.NowFakeUtc())
            {
                this.TempData["BookingError"] = "That time has already passed. Please pick a future slot.";
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            var requestDate = DateOnly.FromDateTime(dateTime.UtcDateTime);
            var availableList = await this.availabilityService.GetAvailableSlotsAsync(requestDate, input.ServiceId, input.HasNailArt);
            if (!availableList.Any(s => s == dateTime))
            {
                this.TempData["BookingError"] = "That time is no longer available. Please choose a different slot.";
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            var id = await this.appointmentsService.AddAsync(userId, input.SalonId, input.ServiceId, dateTime, input.HasNailArt);

            var confirmation = await this.appointmentsService.GetByIdAsync(id);
            try
            {
                await this.emailService.SendBookingConfirmationAsync(confirmation, user.FirstName);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Booking confirmation email failed for appointment {Id}", id);
            }

            return this.RedirectToAction("BookingConfirmed", new { id });
        }

        /// <summary>
        /// Displays the cancellation confirmation page for an appointment.
        /// Only the appointment's owner may access this page.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        [HttpGet]
        public async Task<IActionResult> CancelAppointment(string id)
        {
            var viewModel = await this.appointmentsService.GetByIdAsync(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }

        /// <summary>
        /// Soft-deletes the given appointment and redirects to the appointments list.
        /// Only the appointment's owner may delete it.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        [HttpPost]
        public async Task<IActionResult> DeleteAppointment(string id)
        {
            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            await this.appointmentsService.DeleteAsync(id);

            return this.RedirectToAction("Index");
        }

        /// <summary>
        /// Displays the read-only booking confirmation page after a successful booking.
        /// Only the appointment's owner may access this page.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        [HttpGet]
        public async Task<IActionResult> BookingConfirmed(string id)
        {
            var viewModel = await this.appointmentsService.GetByIdAsync(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }

        /// <summary>
        /// Displays the rating page for a past appointment.
        /// Only the appointment's owner may access this page.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        public async Task<IActionResult> RatePastAppointment(string id)
        {
            var viewModel = await this.appointmentsService.GetByIdAsRatingAsync(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            if (!await this.appointmentsService.IsOwnedByAsync(id, userId))
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }

        /// <summary>
        /// Processes a salon rating submission from a past appointment. Redirects back if the model is invalid or already rated.
        /// </summary>
        /// <param name="rating">The submitted rating data.</param>
        [HttpPost]
        public async Task<IActionResult> RateSalon(AppointmentRatingViewModel rating)
        {
            if (!this.ModelState.IsValid)
            {
                return this.RedirectToAction("RatePastAppointment", new { id = rating.Id });
            }

            var appointment = await this.appointmentsService.GetByIdAsRatingAsync(rating.Id);

            if (appointment == null || !await this.appointmentsService.IsOwnedByAsync(rating.Id, this.userManager.GetUserId(this.User)))
            {
                return this.Forbid();
            }

            if (appointment.IsSalonRatedByTheUser == true)
            {
                return this.RedirectToAction("RatePastAppointment", new { id = rating.Id });
            }

            await this.appointmentsService.RateAppointmentAsync(appointment.Id);
            await this.salonsService.RateSalonAsync(appointment.SalonId, rating.RateValue);

            return this.RedirectToAction("Details", "Salons", new { id = appointment.SalonId });
        }
    }
}
