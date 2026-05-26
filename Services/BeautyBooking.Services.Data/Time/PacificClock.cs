namespace BeautyBooking.Services.Data.Time
{
    using System;

    /// <summary>
    /// Returns the current Pacific wall-clock time encoded as fake-UTC (offset +00:00),
    /// matching the Phase 1 convention used by slot construction and appointment storage.
    /// </summary>
    public class PacificClock : ISystemClock
    {
        // Try the IANA id first — works on Linux and on .NET 6+ Windows (bundled ICU).
        // Fall back to the Windows registry id for stripped-down containers without tzdata.
        private static readonly TimeZoneInfo PacificZone =
            TimeZoneInfo.TryFindSystemTimeZoneById("America/Vancouver", out var tz)
                ? tz
                : TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

        /// <summary>
        /// Returns the current Pacific wall-clock time labeled as +00:00.
        /// The returned value is numerically equal to a Pacific local time but carries no real
        /// UTC offset — it matches how slot start times and stored appointments are encoded in
        /// Phase 1 (see <c>DateTimeParserService.ConvertStrings</c> and
        /// <c>AvailabilityService.GetAvailableSlotsAsync</c>).
        /// </summary>
        public static DateTimeOffset NowFakeUtc()
        {
            var nowPacific = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, PacificZone);
            return new DateTimeOffset(nowPacific.DateTime, TimeSpan.Zero);
        }

        DateTimeOffset ISystemClock.NowFakeUtc() => NowFakeUtc();
    }
}
