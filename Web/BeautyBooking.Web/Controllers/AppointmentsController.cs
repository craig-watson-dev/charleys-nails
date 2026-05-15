namespace BeautyBooking.Web.Controllers
{
    using System;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.DateTimeParser;
    using BeautyBooking.Web.ViewModels.Appointments;
    using BeautyBooking.Web.ViewModels.SalonServices;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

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

        /// <summary>
        /// Initializes a new instance of <see cref="AppointmentsController"/>.
        /// </summary>
        /// <param name="userManager">Manages user identity operations.</param>
        /// <param name="appointmentsService">Service for appointment data operations.</param>
        /// <param name="salonServicesService">Service for salon-service availability checks.</param>
        /// <param name="dateTimeParserService">Service for parsing date and time strings.</param>
        /// <param name="salonsService">Service for rating salons.</param>
        public AppointmentsController(
            UserManager<ApplicationUser> userManager,
            IAppointmentsService appointmentsService,
            ISalonServicesService salonServicesService,
            IDateTimeParserService dateTimeParserService,
            ISalonsService salonsService)
        {
            this.userManager = userManager;
            this.appointmentsService = appointmentsService;
            this.salonServicesService = salonServicesService;
            this.dateTimeParserService = dateTimeParserService;
            this.salonsService = salonsService;
        }

        /// <summary>
        /// Displays the current user's upcoming appointments.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            var viewModel = new AppointmentsListViewModel
            {
                Appointments =
                    await this.appointmentsService.GetUpcomingByUserAsync<AppointmentViewModel>(userId),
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
            var salonService = await this.salonServicesService.GetByIdAsync<SalonServiceSimpleViewModel>(salonId, serviceId);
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
        /// Processes the appointment booking form submission. Redirects back on invalid input or date parse failure.
        /// </summary>
        /// <param name="input">The submitted appointment booking data.</param>
        [HttpPost]
        public async Task<IActionResult> MakeAnAppointment(AppointmentInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            DateTime dateTime;
            try
            {
                dateTime = this.dateTimeParserService.ConvertStrings(input.Date, input.Time);
            }
            catch (System.Exception)
            {
                return this.RedirectToAction("MakeAnAppointment", new { input.SalonId, input.ServiceId });
            }

            var user = await this.userManager.GetUserAsync(this.HttpContext.User);
            var userId = await this.userManager.GetUserIdAsync(user);

            await this.appointmentsService.AddAsync(userId, input.SalonId, input.ServiceId, dateTime);

            return this.RedirectToAction("Index");
        }

        /// <summary>
        /// Displays the cancellation confirmation page for an appointment.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        [HttpGet]
        public async Task<IActionResult> CancelAppointment(string id)
        {
            var viewModel = await this.appointmentsService.GetByIdAsync<AppointmentViewModel>(id);

            if (viewModel == null)
            {
                return new StatusCodeResult(404);
            }

            return this.View(viewModel);
        }

        /// <summary>
        /// Soft-deletes the given appointment and redirects to the appointments list.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        [HttpPost]
        public async Task<IActionResult> DeleteAppointment(string id)
        {
            await this.appointmentsService.DeleteAsync(id);

            return this.RedirectToAction("Index");
        }

        /// <summary>
        /// Displays the rating page for a past appointment.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        public async Task<IActionResult> RatePastAppointment(string id)
        {
            var viewModel = await this.appointmentsService.GetByIdAsync<AppointmentRatingViewModel>(id);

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

            if (rating.IsSalonRatedByTheUser == true)
            {
                return this.RedirectToAction("RatePastAppointment", new { id = rating.Id });
            }

            await this.appointmentsService.RateAppointmentAsync(rating.Id);
            await this.salonsService.RateSalonAsync(rating.SalonId, rating.RateValue);

            return this.RedirectToAction("Details", "Salons", new { id = rating.SalonId });
        }
    }
}
