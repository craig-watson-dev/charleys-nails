// Services/CharleysNails.Services.Data/Appointments/AppointmentsService.cs
namespace CharleysNails.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for appointments.
    /// </summary>
    public class AppointmentsService : IAppointmentsService
    {
        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;
        private readonly IDeletableEntityRepository<AppointmentRating> appointmentRatingsRepository;
        private readonly IRepository<AppointmentStatus> appointmentStatusesRepository;
        private readonly IDeletableEntityRepository<Service> servicesRepository;
        private readonly IAvailabilityService availabilityService;
        private readonly ISystemClock clock;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="AppointmentsService"/> class.
        /// </summary>
        /// <param name="appointmentsRepository">
        /// The appointments repository.
        /// </param>
        /// <param name="appointmentRatingsRepository">
        /// The appointment ratings repository.
        /// </param>
        /// <param name="appointmentStatusesRepository">
        /// The appointment statuses lookup repository.
        /// </param>
        /// <param name="servicesRepository">
        /// The services repository, used to capture the price at booking time
        /// and to keep service rating totals up to date.
        /// </param>
        /// <param name="availabilityService">
        /// Checks that a time is still free before an appointment takes it back.
        /// </param>
        /// <param name="clock">
        /// The system clock abstraction for resolving the current time.
        /// </param>
        public AppointmentsService(
            IDeletableEntityRepository<Appointment> appointmentsRepository,
            IDeletableEntityRepository<AppointmentRating> appointmentRatingsRepository,
            IRepository<AppointmentStatus> appointmentStatusesRepository,
            IDeletableEntityRepository<Service> servicesRepository,
            IAvailabilityService availabilityService,
            ISystemClock clock)
        {
            this.appointmentsRepository = appointmentsRepository;
            this.appointmentRatingsRepository = appointmentRatingsRepository;
            this.appointmentStatusesRepository = appointmentStatusesRepository;
            this.servicesRepository = servicesRepository;
            this.availabilityService = availabilityService;
            this.clock = clock;
        }

        /// <inheritdoc/>
        public async Task<int> AddAsync(
            string userId,
            int serviceId,
            DateTimeOffset scheduledFor,
            bool hasNailArt = false)
        {
            // Capture the price now so later price changes don't rewrite booking history.
            // Nail art has no separate price yet, so only the base service price is stored.
            var service = await this.servicesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == serviceId)
                .Select(x => new { x.Price, x.IsAvailable })
                .FirstOrDefaultAsync();

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service with id '{serviceId}' was not found.");
            }

            if (!service.IsAvailable)
            {
                throw new InvalidOperationException(
                    $"Service with id '{serviceId}' is not currently available.");
            }

            // Phase 1 decision: bookings auto-confirm on creation. Staff can still
            // decline or cancel afterwards through SetStatusAsync.
            var confirmedStatusId = await this.appointmentStatusesRepository
                .AllAsNoTracking()
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Confirmed)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (confirmedStatusId == default)
            {
                throw new InvalidOperationException(
                    "Confirmed appointment status was not found.");
            }

            var appointment = new Appointment
            {
                ScheduledFor = scheduledFor,
                UserId = userId,
                ServiceId = serviceId,
                AppointmentStatusId = confirmedStatusId,
                HasNailArt = hasNailArt,
                PriceAtBooking = service.Price,
            };

            await this.appointmentsRepository.AddAsync(appointment);
            await this.appointmentsRepository.SaveChangesAsync();

            return appointment.Id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var appointment = await this.appointmentsRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null)
            {
                throw new InvalidOperationException(
                    $"Appointment with id '{id}' was not found.");
            }

            this.appointmentsRepository.Delete(appointment);

            await this.appointmentsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetAllAsync()
            => await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .OrderByDescending(x => x.ScheduledFor));

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentStatusViewModel>> GetAllStatusesAsync()
            => await AppointmentStatusMapper.ProjectToViewModels(
                    this.appointmentStatusesRepository
                        .AllAsNoTracking()
                        .OrderBy(x => x.DisplayOrder))
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<AppointmentViewModel?> GetByIdAsync(int id)
            => (await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .Where(x => x.Id == id)))
                .FirstOrDefault();

        /// <inheritdoc/>
        public async Task<AppointmentRatingViewModel?> GetByIdAsRatingAsync(int id)
            => await AppointmentMapper.ProjectToRatingViewModels(
                    this.appointmentsRepository
                        .AllAsNoTracking()
                        .Where(x => x.Id == id))
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<AppointmentDetailsViewModel?> GetDetailsByIdAsync(int id)
        {
            await this.CompletePastAppointmentsAsync();

            var details = await AppointmentMapper.ProjectToDetailsViewModels(
                    this.AppointmentsToDisplay()
                        .Where(x => x.Id == id))
                .FirstOrDefaultAsync();

            if (details == null)
            {
                return null;
            }

            var now = this.clock.NowFakeUtc();

            var timeState = AppointmentStatusRules.GetTimeState(
                details.ScheduledFor,
                AppointmentDuration.GetTotalMinutes(details.ServiceDurationMinutes, details.HasNailArt),
                now);

            details.IsPast = details.ScheduledFor <= now;
            details.HasEnded = timeState == AppointmentTimeState.Past;

            details.AvailableStatuses = AppointmentStatusRules.GetValidTransitions(timeState, details.AppointmentStatusName);

            var rating = await this.appointmentRatingsRepository
                .AllAsNoTracking()
                .Where(x => x.AppointmentId == id)
                .Select(x => new { x.RatingValue, x.ReviewText })
                .FirstOrDefaultAsync();

            if (rating != null)
            {
                details.RatingValue = rating.RatingValue;
                details.ReviewText = rating.ReviewText;
            }

            return details;
        }

        /// <inheritdoc/>
        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var now = this.clock.NowFakeUtc();

            var currentMonthStart = new DateTimeOffset(
                now.Year,
                now.Month,
                1,
                0,
                0,
                0,
                TimeSpan.Zero);

            var rangeStart = currentMonthStart.AddMonths(-11);
            var nextMonthStart = currentMonthStart.AddMonths(1);

            // Confirmed bookings, completed visits and no-shows all count. A confirmed appointment
            // becomes Completed once it has taken place, so counting Confirmed alone would
            // drop every past visit from the totals. No-shows bring in no revenue.
            var countedAppointments = await this.appointmentsRepository
                .AllAsNoTracking()
                .Where(x =>
                    x.ScheduledFor >= rangeStart &&
                    x.ScheduledFor < nextMonthStart &&
                    (x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.Confirmed ||
                     x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.Completed ||
                     x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.NoShow))
                .Select(x => new
                {
                    x.ScheduledFor,
                    x.PriceAtBooking,
                    IsNoShow = x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.NoShow,
                })
                .ToListAsync();

            var currentMonthServices = await this.appointmentsRepository
                .AllAsNoTracking()
                .Where(x =>
                    x.ScheduledFor >= currentMonthStart &&
                    x.ScheduledFor < nextMonthStart)
                .Select(x => x.Service.Name)
                .ToListAsync();

            var pendingAppointmentsCount = await this.appointmentsRepository
                .AllAsNoTracking()
                .CountAsync(x =>
                    x.AppointmentStatus.Name ==
                    GlobalConstants.AppointmentStatuses.Pending);

            var monthLabels = new List<string>();
            var appointmentsByMonth = new List<int>();
            var revenueByMonth = new List<decimal>();

            for (var i = -11; i <= 0; i++)
            {
                var monthStart = currentMonthStart.AddMonths(i);
                var monthEnd = monthStart.AddMonths(1);

                monthLabels.Add(
                    monthStart.ToString(
                        "MMM yyyy",
                        CultureInfo.InvariantCulture));

                appointmentsByMonth.Add(
                    countedAppointments.Count(x =>
                        x.ScheduledFor >= monthStart &&
                        x.ScheduledFor < monthEnd));

                revenueByMonth.Add(
                    countedAppointments
                        .Where(x =>
                            !x.IsNoShow &&
                            x.ScheduledFor >= monthStart &&
                            x.ScheduledFor < monthEnd)
                        .Sum(x => x.PriceAtBooking));
            }

            var serviceGroups = currentMonthServices
                .GroupBy(x => x)
                .OrderBy(x => x.Key)
                .ToList();

            return new DashboardViewModel
            {
                MonthLabels = monthLabels,
                AppointmentsByMonth = appointmentsByMonth,
                RevenueByMonth = revenueByMonth,
                ServiceLabels = serviceGroups
                    .Select(x => x.Key)
                    .ToList(),
                ServiceCountsByMonth = serviceGroups
                    .Select(x => x.Count())
                    .ToList(),
                NoShowsThisMonthCount = countedAppointments.Count(x =>
                    x.IsNoShow &&
                    x.ScheduledFor >= currentMonthStart),
                PendingAppointmentsCount = pendingAppointmentsCount,
            };
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetForDateAsync(
            DateOnly date)
        {
            var start = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);

            var end = start.AddDays(1);

            return await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .Where(x =>
                            x.ScheduledFor >= start &&
                            x.ScheduledFor < end)
                        .OrderBy(x => x.ScheduledFor));
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>>
            GetPastByUserAsync(string userId)
        {
            var now = this.clock.NowFakeUtc();

            return await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .Where(x =>
                            x.UserId == userId &&
                            x.ScheduledFor < now)
                        .OrderByDescending(x => x.ScheduledFor));
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>>
            GetUpcomingByUserAsync(string userId)
        {
            var now = this.clock.NowFakeUtc();

            return await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .Where(x =>
                            x.UserId == userId &&
                            x.ScheduledFor >= now)
                        .OrderBy(x => x.ScheduledFor));
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetAllByUserAsync(string userId)
        {
            return await this.ToViewModelsAsync(
                    this.AppointmentsToDisplay()
                        .Where(x => x.UserId == userId)
                        .OrderByDescending(x => x.ScheduledFor));
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<AppointmentExportViewModel>> GetExportByUserAsync(string userId)
        {
            await this.CompletePastAppointmentsAsync();

            var appointments = await this.AppointmentsToDisplay()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.ScheduledFor)
                .Select(x => new
                {
                    x.Id,
                    Export = new AppointmentExportViewModel
                    {
                        ScheduledFor = x.ScheduledFor,
                        ServiceName = x.Service.Name,
                        StatusName = x.AppointmentStatus.Name,
                        HasNailArt = x.HasNailArt,
                        PriceAtBooking = x.PriceAtBooking,
                    },
                })
                .ToListAsync();

            var ratings = await this.appointmentRatingsRepository
                .AllAsNoTracking()
                .Where(x => x.Appointment.UserId == userId)
                .ToDictionaryAsync(x => x.AppointmentId);

            foreach (var appointment in appointments)
            {
                if (ratings.TryGetValue(appointment.Id, out var rating))
                {
                    appointment.Export.RatingValue = rating.RatingValue;
                    appointment.Export.ReviewText = rating.ReviewText;
                }
            }

            return appointments.Select(x => x.Export).ToList();
        }

        /// <inheritdoc/>
        public async Task<string?> GetOwnerUserIdAsync(int appointmentId)
        {
            return await this.appointmentsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == appointmentId)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> IsOwnedByAsync(int id, string userId)
            => await this.appointmentsRepository
                .AllAsNoTracking()
                .AnyAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

        /// <inheritdoc/>
        public async Task RateAppointmentAsync(int id, int rateValue, string? reviewText = null)
        {
            if (rateValue < 1 || rateValue > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(rateValue),
                    "Rating value must be between 1 and 5.");
            }

            var appointment = await this.appointmentsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new { x.Id, x.ServiceId })
                .FirstOrDefaultAsync();

            if (appointment == null)
            {
                throw new InvalidOperationException(
                    $"Appointment with id '{id}' was not found.");
            }

            var normalizedReview = string.IsNullOrWhiteSpace(reviewText)
                ? null
                : reviewText.Trim();

            // An appointment has one rating row, which a no-show may have removed.
            var rating = await this.appointmentRatingsRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(x => x.AppointmentId == id);

            if (rating == null)
            {
                rating = new AppointmentRating
                {
                    AppointmentId = id,
                    RatingValue = (byte)rateValue,
                    ReviewText = normalizedReview,
                };

                await this.appointmentRatingsRepository.AddAsync(rating);
            }
            else
            {
                rating.RatingValue = (byte)rateValue;
                rating.ReviewText = normalizedReview;
                this.appointmentRatingsRepository.Undelete(rating);
            }

            await this.appointmentRatingsRepository.SaveChangesAsync();

            await this.UpdateServiceRatingAsync(appointment.ServiceId);
        }

        /// <inheritdoc/>
        public async Task SetStatusAsync(int id, string statusName, bool confirmed = false)
        {
            // Checking that the time is free and taking it must run as one step; see BookingGate.
            await BookingGate.Instance.WaitAsync();
            try
            {
                await this.ChangeStatusAsync(id, statusName, confirmed);
            }
            finally
            {
                BookingGate.Instance.Release();
            }
        }

        private async Task ChangeStatusAsync(int id, string statusName, bool confirmed)
        {
            // Includes appointments whose customer or service has since been removed.
            var appointment = await this.appointmentsRepository
                .AllWithDeleted()
                .Include(x => x.Service)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (appointment == null)
            {
                throw new InvalidOperationException(
                    $"Appointment with id '{id}' was not found.");
            }

            var totalMinutes = AppointmentDuration.GetTotalMinutes(
                appointment.Service.DurationMinutes,
                appointment.HasNailArt);

            var timeState = AppointmentStatusRules.GetTimeState(
                appointment.ScheduledFor,
                totalMinutes,
                this.clock.NowFakeUtc());

            var currentStatusName = await this.appointmentStatusesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == appointment.AppointmentStatusId)
                .Select(x => x.Name)
                .FirstAsync();

            if (!AppointmentStatusRules.IsValidTransition(timeState, currentStatusName, statusName))
            {
                throw new InvalidOperationException(
                    $"Cannot change appointment '{id}' from '{currentStatusName}' to '{statusName}' for its current time state ({timeState}).");
            }

            // The page asks too, but it may have been opened before the appointment ended.
            if (timeState == AppointmentTimeState.Past && !confirmed)
            {
                throw new ConfirmationRequiredException(id);
            }

            var statusId = await this.appointmentStatusesRepository
                .AllAsNoTracking()
                .Where(x => x.Name == statusName)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (statusId == default)
            {
                throw new InvalidOperationException(
                    $"Appointment status '{statusName}' was not found.");
            }

            // A declined or cancelled appointment gave up its time, so it may only be confirmed
            // again if nobody else has taken it. A pending one still holds its time.
            if (statusName == GlobalConstants.AppointmentStatuses.Confirmed &&
                currentStatusName is GlobalConstants.AppointmentStatuses.Declined or GlobalConstants.AppointmentStatuses.Cancelled &&
                !await this.availabilityService.IsTimeFreeAsync(appointment.ScheduledFor, totalMinutes, id))
            {
                throw new SlotTakenException(id);
            }

            appointment.AppointmentStatusId = statusId;

            // A visit that did not happen cannot be reviewed, so a review left before staff marked
            // it stops counting.
            var rating = statusName == GlobalConstants.AppointmentStatuses.NoShow
                ? await this.appointmentRatingsRepository.All().FirstOrDefaultAsync(x => x.AppointmentId == id)
                : null;
            if (rating != null)
            {
                this.appointmentRatingsRepository.Delete(rating);
            }

            await this.appointmentsRepository.SaveChangesAsync();

            if (rating != null)
            {
                await this.UpdateServiceRatingAsync(appointment.ServiceId);
            }
        }

        private async Task UpdateServiceRatingAsync(int serviceId)
        {
            var service = await this.servicesRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == serviceId);

            if (service != null)
            {
                var ratings = await this.appointmentRatingsRepository
                    .AllAsNoTracking()
                    .Where(r => r.Appointment.ServiceId == service.Id)
                    .Select(r => (int)r.RatingValue)
                    .ToListAsync();

                service.ReviewCount = ratings.Count;
                service.AverageRating = ratings.Count > 0
                    ? Math.Round((decimal)ratings.Sum() / ratings.Count, 2, MidpointRounding.AwayFromZero)
                    : 0m;

                await this.servicesRepository.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Marks confirmed appointments that have ended as Completed. It runs before appointments
        /// are read rather than on a timer, which would keep a paused demo database awake.
        /// Pending appointments are left alone: nobody confirmed that they would take place.
        /// </summary>
        private async Task CompletePastAppointmentsAsync()
        {
            var now = this.clock.NowFakeUtc();

            // Includes appointments whose customer or service has since been removed.
            var started = await this.appointmentsRepository
                .AllWithDeleted()
                .Include(x => x.Service)
                .Where(x =>
                    !x.IsDeleted &&
                    x.ScheduledFor <= now &&
                    x.AppointmentStatus.Name == GlobalConstants.AppointmentStatuses.Confirmed)
                .ToListAsync();

            var ended = started
                .Where(x => AppointmentStatusRules.GetTimeState(
                    x.ScheduledFor,
                    AppointmentDuration.GetTotalMinutes(x.Service.DurationMinutes, x.HasNailArt),
                    now) == AppointmentTimeState.Past)
                .ToList();

            if (ended.Count == 0)
            {
                return;
            }

            var completedStatusId = await this.appointmentStatusesRepository
                .AllAsNoTracking()
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Completed)
                .Select(x => x.Id)
                .FirstAsync();

            foreach (var appointment in ended)
            {
                appointment.AppointmentStatusId = completedStatusId;
            }

            await this.appointmentsRepository.SaveChangesAsync();
        }

        /// <summary>
        /// Gets the non-deleted appointments, including those whose customer has since closed
        /// their account. The normal query filters also apply to the joined user and service,
        /// which would silently drop those appointments from every list.
        /// </summary>
        private IQueryable<Appointment> AppointmentsToDisplay()
            => this.appointmentsRepository
                .AllAsNoTrackingWithDeleted()
                .Where(x => !x.IsDeleted);

        /// <summary>
        /// Runs the query and marks which appointments have started, by the application clock.
        /// </summary>
        private async Task<List<AppointmentViewModel>> ToViewModelsAsync(IQueryable<Appointment> query)
        {
            await this.CompletePastAppointmentsAsync();

            var appointments = await AppointmentMapper.ProjectToViewModels(query).ToListAsync();
            var now = this.clock.NowFakeUtc();

            foreach (var appointment in appointments)
            {
                appointment.IsPast = appointment.ScheduledFor <= now;
            }

            return appointments;
        }
    }
}
