// Services/CharleysNails.Services.Data/Time/PacificClock.cs
namespace CharleysNails.Services.Data.Time
{
    using System;

    using CharleysNails.Data.Common;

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
                    PacificTime.Zone);

            return new DateTimeOffset(
                nowPacific.DateTime,
                TimeSpan.Zero);
        }

        /// <inheritdoc/>
        DateTimeOffset ISystemClock.NowFakeUtc()
            => NowFakeUtc();
    }
}
