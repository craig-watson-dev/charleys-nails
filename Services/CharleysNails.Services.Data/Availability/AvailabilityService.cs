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
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides appointment availability calculations using configured salon hours,
    /// service duration, existing bookings, cleanup buffers, and optional nail art time.
    /// </summary>
    public class AvailabilityService : IAvailabilityService
    {
        private const int BufferMinutes = GlobalConstants.AppointmentSettings.BufferMinutes;

        private const int NailArtMinutes = GlobalConstants.AppointmentSettings.NailArtExtraDurationMinutes;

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
        public async Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt = false)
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

            if (service == null)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Total time the slot must hold: the service duration plus optional nail-art time.
            var requestedDuration =
                service.DurationMinutes +
                (hasNailArt ? NailArtMinutes : 0);

            // Generate every candidate start time that fits within the day's opening hours.
            var (open, close) = GetWorkingHours(date.DayOfWeek);

            var candidates = GenerateCandidateSlots(
                open,
                close,
                requestedDuration);

            if (candidates.Count == 0)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            // Load the day's existing bookings so candidate slots can be checked for conflicts.
            // Declined and cancelled bookings no longer hold their time, so they are excluded.
            var dayStart = new DateTimeOffset(
                date.Year,
                date.Month,
                date.Day,
                GlobalConstants.AppointmentSettings.DefaultMinute,
                GlobalConstants.AppointmentSettings.DefaultMinute,
                GlobalConstants.AppointmentSettings.DefaultSecond,
                TimeSpan.Zero);

            var dayEnd = dayStart.AddDays(1);

            var existingAppointments = await this.appointmentsRepository
                .AllAsNoTracking()
                .Include(a => a.Service)
                .Where(a =>
                    a.ScheduledFor >= dayStart &&
                    a.ScheduledFor < dayEnd &&
                    a.AppointmentStatus.Name != GlobalConstants.AppointmentStatuses.Declined &&
                    a.AppointmentStatus.Name != GlobalConstants.AppointmentStatuses.Cancelled)
                .ToListAsync();

            // Convert each booking into a blocked time window (its duration plus a cleanup buffer).
            var blockedWindows = existingAppointments
                .Where(a => a.Service != null)
                .Select(a => (
                    Start: a.ScheduledFor,
                    End: a.ScheduledFor.AddMinutes(
                        a.Service.DurationMinutes +
                        (a.HasNailArt ? NailArtMinutes : 0) +
                        BufferMinutes)))
                .ToList();

            // Keep only candidate slots that do not overlap any blocked window.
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

                var slotEnd = slotStart.AddMinutes(requestedDuration);

                // Two intervals overlap when each starts before the other ends.
                var overlaps = blockedWindows.Any(window =>
                    slotStart < window.End &&
                    slotEnd > window.Start);

                if (!overlaps)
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
        /// Gets the salon's opening and closing times for a given day of week,
        /// using the weekend hours for Saturday and Sunday and the weekday hours otherwise.
        /// </summary>
        /// <param name="day">The day of week to get hours for.</param>
        /// <returns>A tuple of the opening and closing times for that day.</returns>
        private static (TimeOnly Open, TimeOnly Close) GetWorkingHours(
            DayOfWeek day)
            => day is DayOfWeek.Saturday or DayOfWeek.Sunday
                ? (
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekendOpeningHour,
                        GlobalConstants.AppointmentSettings.DefaultMinute),
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekendClosingHour,
                        GlobalConstants.AppointmentSettings.DefaultMinute))
                : (
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekdayOpeningHour,
                        GlobalConstants.AppointmentSettings.DefaultMinute),
                    new TimeOnly(
                        GlobalConstants.AppointmentSettings.WeekdayClosingHour,
                        GlobalConstants.AppointmentSettings.DefaultMinute));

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
    }
}
