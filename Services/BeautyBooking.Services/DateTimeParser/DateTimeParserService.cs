namespace BeautyBooking.Services.DateTimeParser
{
    using System;
    using System.Globalization;

    using BeautyBooking.Common;

    /// <summary>
    /// Parses date and time strings from the appointment booking form into a <see cref="DateTime"/> value.
    /// </summary>
    public class DateTimeParserService : IDateTimeParserService
    {
        /// <inheritdoc/>
        public DateTime ConvertStrings(string date, string time)
        {
            string dateString = date + " " + time;
            string format = GlobalConstants.DateTimeFormats.DateTimeFormat;

            DateTime dateTime = DateTime.ParseExact(dateString, format, CultureInfo.InvariantCulture);

            return dateTime;
        }
    }
}
