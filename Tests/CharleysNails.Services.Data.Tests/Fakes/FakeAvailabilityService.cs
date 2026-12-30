namespace CharleysNails.Services.Data.Tests.Fakes
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Availability;

    /// <summary>
    /// Records each search for open slots and answers it with a chosen result.
    /// </summary>
    public class FakeAvailabilityService : IAvailabilityService
    {
        public List<Search> Searches { get; } = [];

        /// <summary>
        /// Gets or sets how to answer a search. By default the day has one slot, at 2:00 PM.
        /// </summary>
        public Func<Search, OpenSlotsResult> Answer { get; set; } =
            search => OpenSlotsResult.Found([CreateSlot(search, 14)]);

        public static OpenSlot CreateSlot(Search search, int hour)
            => new(search.ServiceId, "Test Service", search.Date.ToDateTime(new TimeOnly(hour, 0)), $"{search.Date:yyyy-MM-dd} at {hour}", search.HasNailArt);

        public Task<OpenSlotsResult> FindOpenSlotsAsync(
            int serviceId,
            DateOnly date,
            int fromHour,
            int toHour,
            int maxResults = 5,
            bool hasNailArt = false)
        {
            var search = new Search(serviceId, date, fromHour, toHour, maxResults, hasNailArt);
            this.Searches.Add(search);

            return Task.FromResult(this.Answer(search));
        }

        public Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(DateOnly date, int serviceId, bool hasNailArt = false)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<DateOnly>> GetAvailableDaysAsync(int serviceId, bool hasNailArt, DateOnly from, DateOnly to)
            => throw new NotSupportedException();

        public Task<bool> IsTimeFreeAsync(DateTimeOffset start, int totalMinutes, int ignoredAppointmentId)
            => throw new NotSupportedException();

        public Task<bool> IsTimeTakenAsync(DateTimeOffset start, int serviceId, bool hasNailArt)
            => throw new NotSupportedException();

        public sealed record Search(
            int ServiceId,
            DateOnly Date,
            int FromHour,
            int ToHour,
            int MaxResults,
            bool HasNailArt);
    }
}
