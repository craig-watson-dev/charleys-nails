namespace CharleysNails.Data.Common
{
    using System;

    /// <summary>
    /// The salon's time zone, and conversion of real UTC times to it.
    /// </summary>
    public static class PacificTime
    {
        /// <summary>
        /// Gets the Pacific timezone definition.
        /// </summary>
        /// <remarks>
        /// British Columbia stays at UTC-7 all year since March 2026, unlike the US Pacific zone.
        /// On Windows, .NET treats America/Vancouver as the US zone, so Windows' own zone for
        /// British Columbia comes first. Linux uses the IANA id. The US zone is the last resort,
        /// for a Windows without the 2026 time zone update.
        /// </remarks>
        public static TimeZoneInfo Zone { get; } =
            TimeZoneInfo.TryFindSystemTimeZoneById("British Columbia Standard Time", out var timezone) ||
            TimeZoneInfo.TryFindSystemTimeZoneById("America/Vancouver", out timezone)
                    ? timezone
                    : TimeZoneInfo.FindSystemTimeZoneById(
                        "Pacific Standard Time");

        /// <summary>
        /// Converts a real UTC time, such as when an email was sent, to Pacific time.
        /// </summary>
        /// <param name="utc">The time in UTC. The database returns it without a kind.</param>
        /// <returns>The Pacific wall-clock time.</returns>
        public static DateTime FromUtc(DateTime utc)
            => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
    }
}
