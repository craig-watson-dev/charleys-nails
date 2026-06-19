namespace CharleysNails.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Computes available appointment slots for a given date by:
    /// - applying Charley's working hours,
    /// - generating candidate time slots,
    /// - removing overlaps with existing bookings,
    /// - and accounting for cleanup buffers and optional nail art duration.
    /// </summary>
    public class AvailabilityService : IAvailabilityService
    {
        /// <summary>
        /// Appointment slot grid interval in minutes.
        /// Example: 4:00 PM, 4:30 PM, 5:00 PM, etc.
        /// </summary>
        private const int SlotGranularityMinutes =
            GlobalConstants.AppointmentSettings.SlotGranularityMinutes;

        /// <summary>
        /// Cleanup/preparation buffer added after each appointment.
        /// Prevents back-to-back scheduling collisions.
        /// </summary>
        private const int BufferMinutes =
            GlobalConstants.AppointmentSettings.BufferMinutes;

        /// <summary>
        /// Additional duration added when nail art is requested.
        /// </summary>
        private const int NailArtMinutes =
            GlobalConstants.AppointmentSettings.NailArtExtraDurationMinutes;

        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;
        private readonly IDeletableEntityRepository<Service> servicesRepository;
        private readonly ISystemClock clock;

        /// <summary>
        /// Initializes a new instance of the <see cref="AvailabilityService"/> class.
        /// </summary>
        /// <param name="appointmentsRepository">
        /// Repository used to query existing appointments.
        /// </param>
        /// <param name="servicesRepository">
        /// Repository used to retrieve service durations.
        /// </param>
        /// <param name="clock">
        /// Injectable clock abstraction for deterministic testing.
        /// </param>
        public AvailabilityService(
            IDeletableEntityRepository<Appointment> appointmentsRepository,
            IDeletableEntityRepository<Service> servicesRepository,
            ISystemClock clock)
        {
            this.appointmentsRepository = appointmentsRepository;
            this.servicesRepository = servicesRepository;
            this.clock = clock;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt = false)
        {
            var todayLocal = DateOnly.FromDateTime(this.clock.NowFakeUtc().DateTime);

            // Prevent booking appointments in the past.
            if (date < todayLocal)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Retrieve the requested service to determine appointment duration.
            var service = await this.servicesRepository
                .All()
                .Where(s => s.Id == serviceId)
                .FirstOrDefaultAsync();

            if (service == null)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Total requested duration:
            // base service duration + optional nail art duration.
            var requestedDuration = service.DurationMinutes
                + (hasNailArt ? NailArtMinutes : 0);

            // Determine working hours for the selected day.
            var (open, close) = GetWorkingHours(date.DayOfWeek);

            // Generate all candidate appointment slots.
            var candidates = GenerateCandidateSlots(
                open,
                close,
                requestedDuration);

            if (candidates.Count == 0)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Query all appointments occurring on the selected day.
            var dayStart = new DateTimeOffset(
                date.Year,
                date.Month,
                date.Day,
                GlobalConstants.AppointmentSettings.DefaultMinute,
                GlobalConstants.AppointmentSettings.DefaultMinute,
                GlobalConstants.AppointmentSettings.DefaultSecond,
                TimeSpan.Zero);

            var dayEnd = dayStart.AddDays(1);

            var existing = await this.appointmentsRepository
                .All()
                .Include(a => a.SalonService)
                    .ThenInclude(ss => ss.Service)
                .Where(a => a.DateTime >= dayStart && a.DateTime < dayEnd)
                .ToListAsync();

            // Convert appointments into blocked scheduling windows.
            //
            // Each blocked window includes:
            // - appointment start time
            // - service duration
            // - optional nail art duration
            // - cleanup buffer
            var blocked = existing
                .Where(a => a.SalonService != null && a.SalonService.Service != null)
                .Select(a => (
                    start: a.DateTime,
                    end: a.DateTime.AddMinutes(
                        a.SalonService.Service.DurationMinutes
                        + (a.HasNailArt ? NailArtMinutes : 0)
                        + BufferMinutes)))
                .ToList();

            var results = new List<DateTimeOffset>(candidates.Count);

            // Remove candidate slots that overlap blocked windows.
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

                var slotEnd = slotStart.AddMinutes(requestedDuration);

                bool overlaps = blocked.Any(w =>
                    slotStart < w.end &&
                    slotEnd > w.start);

                if (!overlaps)
                {
                    results.Add(slotStart);
                }
            }

            // If checking today's availability,
            // remove time slots that have already passed.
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
        /// Returns salon opening and closing times for the specified day.
        ///
        /// Weekdays:
        /// 4:00 PM - 8:00 PM
        ///
        /// Weekends:
        /// 10:00 AM - 6:00 PM.
        /// </summary>
        private static (TimeOnly Open, TimeOnly Close) GetWorkingHours(DayOfWeek day)
            => day is DayOfWeek.Saturday or DayOfWeek.Sunday
                ? (
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekendOpeningHour,
                        0),
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekendClosingHour,
                        0))
                : (
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekdayOpeningHour,
                        0),
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekdayClosingHour,
                        0));

        /// <summary>
        /// Generates candidate appointment slots using a fixed interval grid.
        ///
        /// Only slots where the full requested duration fits before closing
        /// are included.
        ///
        /// TimeSpan arithmetic is used to avoid TimeOnly midnight-wrap issues.
        /// </summary>
        private static List<TimeOnly> GenerateCandidateSlots(
            TimeOnly open,
            TimeOnly close,
            int durationMinutes)
        {
            var slots = new List<TimeOnly>();

            var duration = TimeSpan.FromMinutes(durationMinutes);

            var current = open;

            while (current.ToTimeSpan() + duration <= close.ToTimeSpan())
            {
                slots.Add(current);

                current = current.AddMinutes(SlotGranularityMinutes);
            }

            return slots;
        }
    }
}
