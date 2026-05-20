namespace BeautyBooking.Services.DateTimeParser
{
    using System;
    using System.Globalization;

    using BeautyBooking.Common;

    /// <summary>
    /// Parses date and time strings from the appointment booking form into a <see cref="DateTimeOffset"/> value.
    /// </summary>
    public class DateTimeParserService : IDateTimeParserService
    {
        /// <inheritdoc/>
        public DateTimeOffset ConvertStrings(string date, string time)
        {
            string dateString = date + " " + time;
            string format = GlobalConstants.DateTimeFormats.DateTimeFormat;

            DateTime dateTime = DateTime.ParseExact(dateString, format, CultureInfo.InvariantCulture);

            // TODO Phase 2: store in Charley's local timezone (America/Vancouver), not UTC.
            // Phase 1 treats entered time as UTC as a known simplification.
            return new DateTimeOffset(dateTime, TimeSpan.Zero);
        }
    }
}
