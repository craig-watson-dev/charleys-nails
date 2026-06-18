namespace CharleysNails.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Computes available appointment start times for a given date and service.
    /// </summary>
    public interface IAvailabilityService
    {
        /// <summary>
        /// Returns all valid start times (UTC) on <paramref name="date"/> for the given service.
        /// </summary>
        /// <remarks>
        /// Honors Charley's working hours (weekdays 4–8 PM, weekends 10 AM–6 PM), the 30-minute
        /// slot grid, and subtracts existing confirmed appointments including their 10-minute buffer.
        /// The 10-minute buffer is applied only to existing bookings when checking for overlap —
        /// it is not required to fit before closing time.
        /// </remarks>
        /// <param name="date">The calendar date to query.</param>
        /// <param name="serviceId">The id of the requested service (determines duration).</param>
        /// <param name="hasNailArt">When true, adds 30 minutes to the requested service duration.</param>
        /// <returns>
        /// Available start times in ascending order, or an empty sequence if none are available
        /// or the service is not found.
        /// </returns>
        Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt = false);
    }
}
