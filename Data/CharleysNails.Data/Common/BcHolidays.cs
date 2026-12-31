namespace CharleysNails.Data.Common
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Works out British Columbia's statutory holidays for any year. Each is on its own day only: one
    /// that falls on a weekend has no substitute day.
    /// </summary>
    public static class BcHolidays
    {
        /// <summary>
        /// Gets the holidays in a year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>The holidays, earliest first.</returns>
        public static IReadOnlyList<(DateOnly Date, string Name)> GetForYear(int year)
            =>
            [
                (new DateOnly(year, 1, 1), "New Year's Day"),
                (GetMonday(year, 2, 3), "Family Day"),
                (GetEasterSunday(year).AddDays(-2), "Good Friday"),
                (GetMondayOnOrBefore(new DateOnly(year, 5, 24)), "Victoria Day"),
                (new DateOnly(year, 7, 1), "Canada Day"),
                (GetMonday(year, 8, 1), "BC Day"),
                (GetMonday(year, 9, 1), "Labour Day"),
                (new DateOnly(year, 9, 30), "National Day for Truth and Reconciliation"),
                (GetMonday(year, 10, 2), "Thanksgiving"),
                (new DateOnly(year, 11, 11), "Remembrance Day"),
                (new DateOnly(year, 12, 25), "Christmas Day"),
            ];

        /// <summary>
        /// Gets the name of the holiday on a date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>The name, or null if the date is not a holiday.</returns>
        public static string? GetName(DateOnly date)
            => GetForYear(date.Year).FirstOrDefault(x => x.Date == date).Name;

        /// <summary>
        /// Gets the next time each holiday comes around.
        /// </summary>
        /// <param name="from">The first date to include.</param>
        /// <returns>Every holiday once, earliest first.</returns>
        public static IReadOnlyList<(DateOnly Date, string Name)> GetUpcoming(DateOnly from)
        {
            var thisYear = GetForYear(from.Year);

            return thisYear
                .Concat(GetForYear(from.Year + 1))
                .Where(x => x.Date >= from)
                .Take(thisYear.Count)
                .ToList();
        }

        /// <summary>
        /// Gets the first, second, third or fourth Monday of a month.
        /// </summary>
        private static DateOnly GetMonday(int year, int month, int number)
            => GetMondayOnOrBefore(new DateOnly(year, month, number * 7));

        private static DateOnly GetMondayOnOrBefore(DateOnly date)
            => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

        /// <summary>
        /// Gets Easter Sunday with the anonymous Gregorian algorithm, also known as Meeus/Jones/Butcher.
        /// </summary>
        private static DateOnly GetEasterSunday(int year)
        {
            var a = year % 19;
            var b = year / 100;
            var c = year % 100;
            var d = b / 4;
            var e = b % 4;
            var f = (b + 8) / 25;
            var g = (b - f + 1) / 3;
            var h = ((19 * a) + b - d - g + 15) % 30;
            var i = c / 4;
            var k = c % 4;
            var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
            var m = (a + (11 * h) + (22 * l)) / 451;
            var monthAndDay = h + l - (7 * m) + 114;

            return new DateOnly(year, monthAndDay / 31, (monthAndDay % 31) + 1);
        }
    }
}
