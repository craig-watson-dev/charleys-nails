namespace BeautyBooking.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Data.Repositories.Common;
    using BeautyBooking.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Computes available 30-minute appointment slots for a given date, honoring Charley's
    /// working hours and subtracting existing bookings (plus their 10-minute cleanup buffer).
    /// </summary>
    public class AvailabilityService : IAvailabilityService
    {
        private const int SlotGranularityMinutes = 30;
        private const int BufferMinutes = 10;
        private const int NailArtMinutes = 30;

        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;
        private readonly IDeletableEntityRepository<Service> servicesRepository;
        private readonly ISystemClock clock;

        /// <summary>
        /// Initializes a new instance of <see cref="AvailabilityService"/>.
        /// </summary>
        /// <param name="appointmentsRepository">Repository for reading existing appointments.</param>
        /// <param name="servicesRepository">Repository for looking up service durations.</param>
        /// <param name="clock">Clock abstraction; injectable for deterministic testing.</param>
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
            if (date < todayLocal)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            var service = await this.servicesRepository
                .All()
                .Where(s => s.Id == serviceId)
                .FirstOrDefaultAsync();

            if (service == null)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            var requestedDuration = service.DurationMinutes + (hasNailArt ? NailArtMinutes : 0);
            var (open, close) = GetWorkingHours(date.DayOfWeek);
            var candidates = GenerateCandidateSlots(open, close, requestedDuration);

            if (candidates.Count == 0)
            {
                return Enumerable.Empty<DateTimeOffset>();
            }

            var dayStart = new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, TimeSpan.Zero);
            var dayEnd = dayStart.AddDays(1);

            var existing = await this.appointmentsRepository
                .All()
                .Include(a => a.SalonService)
                    .ThenInclude(ss => ss.Service)
                .Where(a => a.DateTime >= dayStart && a.DateTime < dayEnd)
                .ToListAsync();

            // Each existing appointment blocks a window: its start time through end + buffer.
            // The buffer protects the next customer; it is not applied to end-of-day fitting.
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
            foreach (var slot in candidates)
            {
                var slotStart = new DateTimeOffset(
                    date.Year, date.Month, date.Day,
                    slot.Hour, slot.Minute, 0,
                    TimeSpan.Zero);
                var slotEnd = slotStart.AddMinutes(requestedDuration);

                if (!blocked.Any(w => slotStart < w.end && slotEnd > w.start))
                {
                    results.Add(slotStart);
                }
            }

            if (date == todayLocal)
            {
                var nowFakeUtc = this.clock.NowFakeUtc();
                return results.Where(s => s > nowFakeUtc).ToList();
            }

            return results;
        }

        /// <summary>
        /// Returns Charley's opening and closing times for the given day of week.
        /// Weekdays: 4 PM – 8 PM. Weekends: 10 AM – 6 PM.
        /// </summary>
        private static (TimeOnly Open, TimeOnly Close) GetWorkingHours(DayOfWeek day)
            => day is DayOfWeek.Saturday or DayOfWeek.Sunday
                ? (new TimeOnly(10, 0), new TimeOnly(18, 0))
                : (new TimeOnly(16, 0), new TimeOnly(20, 0));

        /// <summary>
        /// Generates candidate slot start times on a 30-minute grid between open and close,
        /// including only slots where the full <paramref name="durationMinutes"/> fits by close.
        /// Uses TimeSpan arithmetic to avoid TimeOnly midnight-wrap edge cases.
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
