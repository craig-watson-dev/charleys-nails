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
        /// Checks whether a time is clear of other active bookings, including the buffer that is
        /// kept before and after each one. Opening hours are not checked.
        /// </summary>
        /// <param name="start">The start time.</param>
        /// <param name="totalMinutes">The full length in minutes, including any nail art.</param>
        /// <param name="ignoredAppointmentId">The appointment the time is for, which cannot conflict with itself.</param>
        /// <returns>True if no other active booking is in the way; otherwise false.</returns>
        Task<bool> IsTimeFreeAsync(DateTimeOffset start, int totalMinutes, int ignoredAppointmentId);
    }
}
