namespace CharleysNails.Web.Controllers
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Messaging;
    using CharleysNails.Web.Helpers;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Public controller for browsing the salon's available services.
    /// </summary>
    public class ServicesController : BaseController
    {
        private readonly IServicesService servicesService;
        private readonly IAppointmentsService appointmentsService;
        private readonly IAvailabilityService availabilityService;
        private readonly Microsoft.AspNetCore.Identity.UserManager<CharleysNails.Data.Models.ApplicationUser> userManager;
        private readonly ISalonsService salonsService;
        private readonly IEmailService emailService;
        private readonly ILogger<ServicesController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServicesController"/> class.
        /// </summary>
        /// <param name="servicesService">Service for retrieving service catalogue data.</param>
        /// <param name="appointmentsService">Service for appointment data operations.</param>
        /// <param name="availabilityService">Service for computing available appointment slots.</param>
        /// <param name="userManager">Manages user identity operations.</param>
        /// <param name="salonsService">Service for salon data, used for the confirmation email.</param>
        /// <param name="emailService">Sends the booking confirmation email.</param>
        /// <param name="logger">Logs booking confirmation email failures.</param>
        public ServicesController(
            IServicesService servicesService,
            IAppointmentsService appointmentsService,
            IAvailabilityService availabilityService,
            Microsoft.AspNetCore.Identity.UserManager<CharleysNails.Data.Models.ApplicationUser> userManager,
            ISalonsService salonsService,
            IEmailService emailService,
            ILogger<ServicesController> logger)
        {
            this.servicesService = servicesService;
            this.appointmentsService = appointmentsService;
            this.availabilityService = availabilityService;
            this.userManager = userManager;
            this.salonsService = salonsService;
            this.emailService = emailService;
            this.logger = logger;
        }

        /// <summary>
        /// Displays the public grid of available services. The booking form can be opened with a time
        /// already chosen. If it has been taken, the form asks for another; if it is not valid, it is ignored.
        /// </summary>
        /// <param name="openBooking">Whether to open the booking form.</param>
        /// <param name="serviceId">The service to choose.</param>
        /// <param name="date">The date to choose, as yyyy-MM-dd.</param>
        /// <param name="time">The time to choose, as HH:mm.</param>
        /// <param name="nailArt">Whether to add nail art.</param>
        /// <returns>The services listing view, or the login page if a time is chosen but nobody is signed in.</returns>
        public async Task<IActionResult> Index(
            bool openBooking = false,
            int? serviceId = null,
            DateOnly? date = null,
            TimeOnly? time = null,
            bool nailArt = false)
        {
            if (openBooking && this.ModelState.IsValid && serviceId != null && date != null && time != null)
            {
                // The same check as when the form is submitted.
                var start = new DateTimeOffset(date.Value.ToDateTime(time.Value), TimeSpan.Zero);
                var isFree = (await this.availabilityService.GetAvailableSlotsAsync(date.Value, serviceId.Value, nailArt)).Contains(start);
                if (isFree && this.User.Identity?.IsAuthenticated != true)
                {
                    // The login page returns to this address, so the choices are kept.
                    return this.Challenge();
                }

                if (isFree || await this.availabilityService.IsTimeTakenAsync(start, serviceId.Value, nailArt))
                {
                    // Without a time, the page says that it was just booked.
                    this.ViewData["BookingPrefill"] = new AppointmentInputModel
                    {
                        ServiceId = serviceId.Value,
                        Date = date.Value.ToString(GlobalConstants.DateTimeFormats.DateFormat, CultureInfo.InvariantCulture),
                        Time = isFree ? time.Value.ToString(GlobalConstants.DateTimeFormats.TimeFormat, CultureInfo.InvariantCulture) : string.Empty,
                        HasNailArt = nailArt,
                    };
                }
            }

            var services = await this.servicesService.GetAllAvailableAsync();

            return this.View(services);
        }

        /// <summary>
        /// Returns available time slots for a given date, service, and nail-art option.
        /// </summary>
        /// <param name="date">The date to find available slots for.</param>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="hasNailArt">Whether nail-art duration should be included.</param>
        /// <returns>JSON list of available slots with display and value forms.</returns>
        [HttpGet]
        [EnableRateLimiting(RateLimitPolicies.Availability)]
        public async Task<IActionResult> AvailableSlots(DateOnly date, int serviceId, bool hasNailArt = false)
        {
            var slots = await this.availabilityService.GetAvailableSlotsAsync(date, serviceId, hasNailArt);
            var result = slots.Select(s => s.UtcDateTime.ToString(
                "yyyy-MM-ddTHH:mm:ss",
                System.Globalization.CultureInfo.InvariantCulture));
            return this.Json(result);
        }

        /// <summary>
        /// Returns the days within a single month that have at least one available slot.
        /// </summary>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="hasNailArt">Whether nail-art duration should be included.</param>
        /// <param name="year">The calendar year to scan.</param>
        /// <param name="month">The calendar month (1-12) to scan.</param>
        /// <returns>JSON list of available days as "yyyy-MM-dd" strings.</returns>
        [HttpGet]
        [EnableRateLimiting(RateLimitPolicies.Availability)]
        public async Task<IActionResult> AvailableDays(int serviceId, bool hasNailArt, int year, int month)
        {
            // Out-of-range values would otherwise throw and surface as a 500.
            if (month < 1 || month > 12 || year < DateOnly.MinValue.Year || year > DateOnly.MaxValue.Year)
            {
                return this.BadRequest("Year or month is out of range.");
            }

            var days = await this.availabilityService.GetAvailableDaysAsync(
                serviceId,
                hasNailArt,
                new DateOnly(year, month, 1),
                new DateOnly(year, month, DateTime.DaysInMonth(year, month)));

            return this.Json(days.Select(x => x.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
        }

        /// <summary>
        /// Returns the statutory holidays in a year, which the calendar names on its closed days.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>JSON object with each holiday's name by its "yyyy-MM-dd" date.</returns>
        [HttpGet]
        [EnableRateLimiting(RateLimitPolicies.Availability)]
        public IActionResult Holidays(int year)
        {
            if (year < DateOnly.MinValue.Year || year > DateOnly.MaxValue.Year)
            {
                return this.BadRequest("Year is out of range.");
            }

            return this.Json(BcHolidays.GetForYear(year).ToDictionary(
                x => x.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                x => x.Name));
        }

        /// <summary>
        /// Processes the appointment booking form submission from the Services page.
        /// </summary>
        /// <param name="input">The submitted booking details.</param>
        /// <returns>A redirect to the customer's appointments, or back to the Services page on error.</returns>
        [HttpPost]
        [BookingLogin]
        [EnableRateLimiting(RateLimitPolicies.Booking)]
        public async Task<IActionResult> BookAppointment(AppointmentInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                this.PreserveBookingInput(input);
                this.PreserveBookingFieldErrors();
                return this.RedirectToAction("Index");
            }

            DateTimeOffset dateTime;
            try
            {
                dateTime = DateTimeOffset.ParseExact(
                    $"{input.Date} {input.Time}",
                    GlobalConstants.DateTimeFormats.DateTimeFormat,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.AssumeUniversal);
            }
            catch
            {
                this.PreserveBookingInput(input);
                this.TempData["BookingDateError"] = "Please pick a day.";
                this.TempData["BookingTimeError"] = "Please pick a time.";
                return this.RedirectToAction("Index");
            }

            var requestDate = DateOnly.FromDateTime(dateTime.UtcDateTime);
            var userId = this.userManager.GetUserId(this.User);
            if (userId == null)
            {
                return this.Challenge();
            }

            int id;

            // The availability check and the insert must run as one step; see BookingGate.
            await BookingGate.Instance.WaitAsync();
            try
            {
                var availableSlots = await this.availabilityService.GetAvailableSlotsAsync(requestDate, input.ServiceId, input.HasNailArt);
                if (!availableSlots.Any(s => s == dateTime))
                {
                    this.PreserveBookingInput(input);
                    this.TempData["BookingTimeError"] = "That time is no longer available. Please choose a different slot.";
                    return this.RedirectToAction("Index");
                }

                id = await this.appointmentsService.AddAsync(userId, input.ServiceId, dateTime, input.HasNailArt);
            }
            finally
            {
                BookingGate.Instance.Release();
            }

            await this.TrySendBookingConfirmationAsync(id);

            this.TempData["BookingSuccess"] = "Your appointment has been booked!";
            return this.RedirectToAction("Details", "Appointments", new { id });
        }

        /// <summary>
        /// Sends the booking confirmation email. The booking is already saved, so a failure
        /// here is logged and swallowed rather than shown to the customer.
        /// </summary>
        /// <param name="appointmentId">The id of the newly created appointment.</param>
        private async Task TrySendBookingConfirmationAsync(int appointmentId)
        {
            try
            {
                var user = await this.userManager.GetUserAsync(this.User);
                var details = await this.appointmentsService.GetDetailsByIdAsync(appointmentId);

                if (user == null || details == null)
                {
                    this.logger.LogWarning(
                        "Booking confirmation email skipped for appointment {AppointmentId}: user or appointment not found.",
                        appointmentId);
                    return;
                }

                var salonId = await this.salonsService.GetSingleIdAsync();
                var salon = salonId == null ? null : await this.salonsService.GetByIdForEditAsync(salonId.Value);
                var salonName = string.IsNullOrWhiteSpace(salon?.Name) ? GlobalConstants.SystemName : salon.Name;

                // ScheduledFor is fake-UTC (Pacific wall-clock), so its DateTime is the local time to show.
                await this.emailService.SendBookingConfirmationAsync(
                    user,
                    details.ServiceName,
                    salonName,
                    details.ScheduledFor.DateTime);
            }
            catch (Exception ex)
            {
                this.logger.LogError(
                    ex,
                    "Booking confirmation email failed for appointment {AppointmentId}.",
                    appointmentId);
            }
        }

        private void PreserveBookingInput(AppointmentInputModel input)
        {
            this.TempData["BookingServiceId"] = input.ServiceId;
            this.TempData["BookingDate"] = input.Date;
            this.TempData["BookingTime"] = input.Time;
            this.TempData["BookingHasNailArt"] = input.HasNailArt;
        }

        private void PreserveBookingFieldErrors()
        {
            this.PreserveBookingFieldError(nameof(AppointmentInputModel.ServiceId), "BookingServiceError");
            this.PreserveBookingFieldError(nameof(AppointmentInputModel.Date), "BookingDateError");
            this.PreserveBookingFieldError(nameof(AppointmentInputModel.Time), "BookingTimeError");
        }

        private void PreserveBookingFieldError(string fieldName, string tempDataKey)
        {
            if (this.ModelState.TryGetValue(fieldName, out var entry))
            {
                var error = entry.Errors.FirstOrDefault();
                if (error != null)
                {
                    this.TempData[tempDataKey] = error.ErrorMessage;
                }
            }
        }
    }
}
