// Services/CharleysNails.Services.Data/Availability/IAvailabilityService.cs
namespace CharleysNails.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines availability operations for appointment scheduling.
    /// </summary>
    public interface IAvailabilityService
    {
        /// <summary>
        /// Gets all available appointment start times for the selected date and service.
        /// </summary>
        /// <param name="date">
        /// The appointment date to query.
        /// </param>
        /// <param name="serviceId">
        /// The id of the requested service.
        /// </param>
        /// <param name="hasNailArt">
        /// A value indicating whether nail art duration should be added.
        /// </param>
        /// <returns>
        /// A collection of available appointment start times.
        /// </returns>
        Task<IEnumerable<DateTimeOffset>> GetAvailableSlotsAsync(
            DateOnly date,
            int serviceId,
            bool hasNailArt = false);

        /// <summary>
        /// Gets the days in a date range that have at least one available start time.
        /// </summary>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="hasNailArt">Whether nail art duration should be added.</param>
        /// <param name="from">The first day to check.</param>
        /// <param name="to">The last day to check, included in the range.</param>
        /// <returns>The available days, earliest first.</returns>
        Task<IReadOnlyList<DateOnly>> GetAvailableDaysAsync(
            int serviceId,
            bool hasNailArt,
            DateOnly from,
            DateOnly to);

        /// <summary>
        /// Finds the first available start times within a window of hours on one day.
        /// </summary>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="date">The Pacific date to search.</param>
        /// <param name="fromHour">The hour the window opens, 0 to 23. A slot may start exactly then.</param>
        /// <param name="toHour">The hour the window closes, 0 to 23. A slot must start before then, but may end later.</param>
        /// <param name="maxResults">The most slots to return, at least 1.</param>
        /// <param name="hasNailArt">Whether nail art duration should be added.</param>
        /// <returns>The slots, or the reason the search was not run.</returns>
        Task<OpenSlotsResult> FindOpenSlotsAsync(
            int serviceId,
            DateOnly date,
            int fromHour,
            int toHour,
            int maxResults = 5,
            bool hasNailArt = false);

        /// <summary>
        /// Checks whether a time is clear of other active bookings, including the buffer that is
        /// kept before and after each one. Opening hours are not checked.
        /// </summary>
        /// <param name="start">The start time.</param>
        /// <param name="totalMinutes">The full length in minutes, including any nail art.</param>
        /// <param name="ignoredAppointmentId">The appointment the time is for, which cannot conflict with itself.</param>
        /// <returns>True if no other active booking is in the way; otherwise false.</returns>
        Task<bool> IsTimeFreeAsync(DateTimeOffset start, int totalMinutes, int ignoredAppointmentId);

        /// <summary>
        /// Checks whether a time would be offered if no other booking was in the way.
        /// </summary>
        /// <param name="start">The start time.</param>
        /// <param name="serviceId">The id of the requested service.</param>
        /// <param name="hasNailArt">Whether nail art duration should be added.</param>
        /// <returns>True if only another booking is in the way; false if the time is free, or was never offered.</returns>
        Task<bool> IsTimeTakenAsync(DateTimeOffset start, int serviceId, bool hasNailArt);
    }
}
