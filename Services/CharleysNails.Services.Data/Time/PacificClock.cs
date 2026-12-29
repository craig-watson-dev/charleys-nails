// Services/CharleysNails.Services.Data/Time/PacificClock.cs
namespace CharleysNails.Services.Data.Time
{
    using System;

    /// <summary>
    /// Provides the current Pacific wall-clock time encoded as UTC (+00:00).
    /// </summary>
    /// <remarks>
    /// This application currently stores appointment times using a Phase 1
    /// "fake UTC" convention:
    ///
    /// - Pacific local times are converted into a <see cref="DateTimeOffset"/>
    ///   with a zero UTC offset.
    /// - The numeric wall-clock time is preserved.
    /// - No real timezone conversion is performed.
    ///
    /// Example:
    ///
    /// 4:00 PM Pacific is stored as:
    ///
    /// 2026-06-18T16:00:00+00:00
    ///
    /// rather than the real UTC equivalent:
    ///
    /// 2026-06-18T23:00:00+00:00
    ///
    /// This temporary strategy keeps scheduling logic consistent between:
    ///
    /// - local development environments,
    /// - Azure hosting,
    /// - and SQLite/SQL Server storage.
    ///
    /// A future Phase 2 migration should replace this with proper timezone-aware storage.
    /// </remarks>
    public class PacificClock : ISystemClock
    {
        /// <summary>
        /// Pacific timezone definition.
        /// </summary>
        /// <remarks>
        /// Uses the IANA timezone id first for Linux and modern .NET environments,
        /// then falls back to the Windows registry timezone id.
        /// </remarks>
        private static readonly TimeZoneInfo PacificZone =
            TimeZoneInfo.TryFindSystemTimeZoneById(
                "America/Vancouver",
                out var timezone)
                    ? timezone
                    : TimeZoneInfo.FindSystemTimeZoneById(
                        "Pacific Standard Time");

        /// <summary>
        /// Gets the current Pacific wall-clock time encoded as fake UTC.
        /// </summary>
        /// <returns>
        /// A Pacific local time represented with a UTC (+00:00) offset.
        /// </returns>
        public static DateTimeOffset NowFakeUtc()
        {
            var nowPacific =
                TimeZoneInfo.ConvertTime(
                    DateTimeOffset.UtcNow,
                    PacificZone);

            return new DateTimeOffset(
                nowPacific.DateTime,
                TimeSpan.Zero);
        }

        /// <summary>
        /// Converts a real UTC time, such as when an email was sent, to Pacific time for display.
        /// </summary>
        /// <param name="utc">The time in UTC. The database returns it without a kind.</param>
        /// <returns>The Pacific wall-clock time.</returns>
        public static DateTime FromUtc(DateTime utc)
            => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), PacificZone);

        /// <inheritdoc/>
        DateTimeOffset ISystemClock.NowFakeUtc()
            => NowFakeUtc();
    }
}
