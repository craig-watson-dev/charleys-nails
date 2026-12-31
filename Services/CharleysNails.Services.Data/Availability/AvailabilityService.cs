// Services/CharleysNails.Services.Data/Availability/AvailabilityService.cs
namespace CharleysNails.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides appointment availability calculations using configured salon hours,
    /// service duration, existing bookings, cleanup buffers, and optional nail art time.
    /// </summary>
    public class AvailabilityService : IAvailabilityService
    {
        private const int BufferMinutes = GlobalConstants.AppointmentSettings.BufferMinutes;

        private const int SlotGranularityMinutes = GlobalConstants.AppointmentSettings.SlotGranularityMinutes;

        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;
        private readonly ISystemClock clock;
        private readonly IDeletableEntityRepository<Service> servicesRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AvailabilityService"/> class.
        /// </summary>
        /// <param name="appointmentsRepository">The appointments repository.</param>
        /// <param name="servicesRepository">The services repository.</param>
        /// <param name="clock">The system clock abstraction.</param>
        public AvailabilityService(
            IDeletableEntityRepository<Appointment> appointmentsRepository,
            IDeletableEntityRepository<Service> servicesRepository,
            ISystemClock clock)
        {
            this.appointmentsRepository = appointmentsRepository;
            this.clock = clock;
            this.servicesRepository = servicesRepository;
        }

        /// <inheritdoc/>
        public Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt = false)
            => this.GetSlotsAsync(date, serviceId, hasNailArt, includeTaken: false);

        /// <inheritdoc/>
        public async Task<bool> IsTimeTakenAsync(DateTimeOffset start, int serviceId, bool hasNailArt)
        {
            var date = DateOnly.FromDateTime(start.DateTime);

            return (await this.GetSlotsAsync(date, serviceId, hasNailArt, includeTaken: true)).Contains(start) &&
                !(await this.GetSlotsAsync(date, serviceId, hasNailArt, includeTaken: false)).Contains(start);
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<DateOnly>> GetAvailableDaysAsync(
            int serviceId,
            bool hasNailArt,
            DateOnly from,
            DateOnly to)
        {
            var days = new List<DateOnly>();

            // Counting day numbers, because adding a day to the last date there is would throw.
            for (var dayNumber = from.DayNumber; dayNumber <= to.DayNumber; dayNumber++)
            {
                var date = DateOnly.FromDayNumber(dayNumber);
                var slots = await this.GetAvailableSlotsAsync(date, serviceId, hasNailArt);
                if (slots.Any())
                {
                    days.Add(date);
                }
            }

            return days;
        }

        /// <inheritdoc/>
        public async Task<OpenSlotsResult> FindOpenSlotsAsync(
            int serviceId,
            DateOnly date,
            int fromHour,
            int toHour,
            int maxResults = 5,
            bool hasNailArt = false)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(maxResults, 1);

            if (fromHour < 0 || toHour > 23 || fromHour >= toHour)
            {
                return OpenSlotsResult.Invalid(OpenSlotsError.InvalidHours);
            }

            var today = DateOnly.FromDateTime(this.clock.NowFakeUtc().DateTime);

            if (date < today)
            {
                return OpenSlotsResult.Invalid(OpenSlotsError.DateInPast);
            }

            // Before the limit on how far ahead, because the salon is closed on a holiday however far off it is.
            if (BcHolidays.GetName(date) is { } holiday)
            {
                return OpenSlotsResult.ClosedForHoliday(
                    holiday,
                    GlobalConstants.AppointmentSettings.GetNextOpenDay(date));
            }

            if (date > today.AddDays(GlobalConstants.AppointmentSettings.MaxSearchDaysAhead))
            {
                return OpenSlotsResult.Invalid(OpenSlotsError.DateTooFarAhead);
            }

            if (GlobalConstants.AppointmentSettings.GetOpeningHours(date) == null)
            {
                return OpenSlotsResult.Invalid(OpenSlotsError.Closed);
            }

            // GetAvailableSlotsAsync returns no slots for an unknown service, the same as for a full day.
            var serviceName = await this.servicesRepository
                .AllAsNoTracking()
                .Where(s => s.Id == serviceId && s.IsAvailable)
                .Select(s => s.Name)
                .FirstOrDefaultAsync();

            if (serviceName == null)
            {
                return OpenSlotsResult.Invalid(OpenSlotsError.UnknownService);
            }

            var slots = await this.GetAvailableSlotsAsync(date, serviceId, hasNailArt);

            return OpenSlotsResult.Found(slots
                .Where(s => s.Hour >= fromHour && s.Hour < toHour)
                .Take(maxResults)
                .Select(s => new OpenSlot(serviceId, serviceName, s.DateTime, s.ToDisplayString(), hasNailArt))
                .ToList());
        }

        /// <inheritdoc/>
        public async Task<bool> IsTimeFreeAsync(DateTimeOffset start, int totalMinutes, int ignoredAppointmentId)
            => IsClear(
                start,
                totalMinutes,
                await this.GetActiveBookingsAsync(DateOnly.FromDateTime(start.DateTime), ignoredAppointmentId));

        /// <summary>
        /// Checks that a time leaves the cleanup buffer free before and after every booking.
        /// </summary>
        private static bool IsClear(
            DateTimeOffset start,
            int totalMinutes,
            List<(DateTimeOffset Start, DateTimeOffset End)> bookings)
        {
            var end = start.AddMinutes(totalMinutes);

            return bookings.All(booking =>
                start >= booking.End.AddMinutes(BufferMinutes) ||
                end.AddMinutes(BufferMinutes) <= booking.Start);
        }

        /// <summary>
        /// Generates every candidate start time between the opening and closing times,
        /// stepping by the configured slot granularity, that leaves enough room for the
        /// full requested duration before closing.
        /// </summary>
        /// <param name="open">The opening time.</param>
        /// <param name="close">The closing time.</param>
        /// <param name="durationMinutes">The requested appointment duration in minutes.</param>
        /// <returns>A list of candidate appointment start times.</returns>
        private static List<TimeOnly> GenerateCandidateSlots(
            TimeOnly open,
            TimeOnly close,
            int durationMinutes)
        {
            var slots = new List<TimeOnly>();
            var duration = TimeSpan.FromMinutes(durationMinutes);
            var current = open;

            // Add start times until the appointment would no longer finish before closing.
            while (current.ToTimeSpan() + duration <= close.ToTimeSpan())
            {
                slots.Add(current);

                current = current.AddMinutes(SlotGranularityMinutes);
            }

            return slots;
        }

        /// <summary>
        /// Gets the start times for a service on a day, with or without those that a booking is in the way of.
        /// </summary>
        private async Task<IEnumerable<DateTimeOffset>> GetSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt,
            bool includeTaken)
        {
            // Reject dates in the past outright; nothing is bookable before today.
            var todayLocal =
                DateOnly.FromDateTime(this.clock.NowFakeUtc().DateTime);

            if (date < todayLocal)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // The service determines how long each slot must be; unknown service means no availability.
            var service = await this.servicesRepository
                .AllAsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (service == null || !service.IsAvailable)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Total time the slot must hold: the service duration plus optional nail-art time.
            var requestedDuration =
                AppointmentDuration.GetTotalMinutes(service.DurationMinutes, hasNailArt);

            // Generate every candidate start time that fits within the day's opening hours.
            if (GlobalConstants.AppointmentSettings.GetOpeningHours(date) is not { } hours)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            var candidates = GenerateCandidateSlots(
                new TimeOnly(hours.Open, 0),
                new TimeOnly(hours.Close, 0),
                requestedDuration);

            if (candidates.Count == 0)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            var bookings = includeTaken ? [] : await this.GetActiveBookingsAsync(date);

            // Keep only candidate slots that are clear of every existing booking.
            var results = new List<DateTimeOffset>(candidates.Count);

            foreach (var slot in candidates)
            {
                var slotStart = new DateTimeOffset(
                    date.Year,
                    date.Month,
                    date.Day,
                    slot.Hour,
                    slot.Minute,
                    GlobalConstants.AppointmentSettings.DefaultSecond,
                    TimeSpan.Zero);

                if (IsClear(slotStart, requestedDuration, bookings))
                {
                    results.Add(slotStart);
                }
            }

            // For today, also drop any slot that has already passed.
            if (date == todayLocal)
            {
                var nowFakeUtc = this.clock.NowFakeUtc();

                return results
                    .Where(s => s > nowFakeUtc)
                    .ToList();
            }

            return results;
        }

        /// <summary>
        /// Gets the start and end of each booking on a day. Declined and cancelled bookings no
        /// longer hold their time, so they are left out.
        /// </summary>
        private async Task<List<(DateTimeOffset Start, DateTimeOffset End)>> GetActiveBookingsAsync(
            DateOnly date,
            int? ignoredAppointmentId = null)
        {
            var dayStart = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            var dayEnd = date == DateOnly.MaxValue ? DateTimeOffset.MaxValue : dayStart.AddDays(1);

            var appointments = await this.appointmentsRepository
                .AllAsNoTracking()
                .Include(a => a.Service)
                .Where(a =>
                    a.Id != ignoredAppointmentId &&
                    a.ScheduledFor >= dayStart &&
                    a.ScheduledFor < dayEnd &&
                    a.AppointmentStatus.Name != GlobalConstants.AppointmentStatuses.Declined &&
                    a.AppointmentStatus.Name != GlobalConstants.AppointmentStatuses.Cancelled)
                .ToListAsync();

            return appointments
                .Where(a => a.Service != null)
                .Select(a => (
                    Start: a.ScheduledFor,
                    End: a.ScheduledFor.AddMinutes(
                        AppointmentDuration.GetTotalMinutes(a.Service.DurationMinutes, a.HasNailArt))))
                .ToList();
        }
    }
}
