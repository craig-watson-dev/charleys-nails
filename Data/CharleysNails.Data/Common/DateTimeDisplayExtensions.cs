namespace CharleysNails.Data.Common
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Formats dates, with or without times, the same way on every page, in emails and in downloads.
    /// The culture is fixed, so the server's own settings cannot switch the times to 24-hour.
    /// </summary>
    public static class DateTimeDisplayExtensions
    {
        /// <summary>
        /// Formats a date and time, such as "Tuesday, 29 December 2026 9:39 PM".
        /// </summary>
        /// <param name="value">The date and time to show.</param>
        /// <returns>The formatted text.</returns>
        public static string ToDisplayString(this DateTime value)
            => value.ToString(GlobalConstants.DateTimeFormats.DisplayFormat, CultureInfo.InvariantCulture);

        /// <summary>
        /// Formats a date and time, such as "Tuesday, 29 December 2026 9:39 PM". The offset is not applied.
        /// </summary>
        /// <param name="value">The date and time to show.</param>
        /// <returns>The formatted text.</returns>
        public static string ToDisplayString(this DateTimeOffset value)
            => value.DateTime.ToDisplayString();

        /// <summary>
        /// Formats a date without its time, such as "Tuesday, 29 December 2026".
        /// </summary>
        /// <param name="value">The date to show.</param>
        /// <returns>The formatted text.</returns>
        public static string ToDateDisplayString(this DateTime value)
            => value.ToString(GlobalConstants.DateTimeFormats.DateDisplayFormat, CultureInfo.InvariantCulture);

        /// <summary>
        /// Formats a time without its date, such as "9:39 PM". The offset is not applied.
        /// </summary>
        /// <param name="value">The date and time to show the time of.</param>
        /// <returns>The formatted text.</returns>
        public static string ToTimeDisplayString(this DateTimeOffset value)
            => value.ToString(GlobalConstants.DateTimeFormats.TimeFormat, CultureInfo.InvariantCulture);
    }
}
