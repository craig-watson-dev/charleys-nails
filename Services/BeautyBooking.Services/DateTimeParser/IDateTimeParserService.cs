namespace BeautyBooking.Services.DateTimeParser
{
    using System;

    /// <summary>
    /// Defines an operation for parsing date and time strings into a <see cref="DateTimeOffset"/> value.
    /// </summary>
    public interface IDateTimeParserService
    {
        /// <summary>
        /// Combines a date string and a time string into a single <see cref="DateTimeOffset"/> using the application's configured format.
        /// </summary>
        /// <param name="date">The date string (format: dd-MM-yyyy).</param>
        /// <param name="time">The time string (format: h:mmtt).</param>
        /// <returns>The parsed <see cref="DateTimeOffset"/> value.</returns>
        DateTimeOffset ConvertStrings(string date, string time);
    }
}
