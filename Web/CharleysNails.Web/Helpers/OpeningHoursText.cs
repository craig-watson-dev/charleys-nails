// Web/CharleysNails.Web/Helpers/OpeningHoursText.cs
namespace CharleysNails.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using CharleysNails.Data.Common;

    /// <summary>
    /// Describes the salon's opening hours, from the same settings that decide which slots are offered.
    /// </summary>
    public static class OpeningHoursText
    {
        /// <summary>
        /// Gets the week's hours from Monday, with neighbouring days that share hours on one line.
        /// </summary>
        /// <returns>The lines, such as "Monday–Friday" with "10 am–7 pm".</returns>
        public static IReadOnlyList<(string Days, string Hours)> GetLines()
        {
            var groups = new List<(DayOfWeek First, DayOfWeek Last, string Hours)>();

            foreach (var day in Enumerable.Range(1, 7).Select(x => (DayOfWeek)(x % 7)))
            {
                var hours = Describe(day);
                if (groups.Count > 0 && groups[^1].Hours == hours)
                {
                    groups[^1] = (groups[^1].First, day, hours);
                }
                else
                {
                    groups.Add((day, day, hours));
                }
            }

            return groups
                .Select(x => (x.First == x.Last ? $"{x.First}" : $"{x.First}–{x.Last}", x.Hours))
                .ToList();
        }

        private static string Describe(DayOfWeek day)
            => GlobalConstants.AppointmentSettings.GetWeeklyOpeningHours(day) is { } hours
                ? $"{FormatHour(hours.Open)}–{FormatHour(hours.Close)}"
                : "Closed";

        private static string FormatHour(int hour)
            => $"{(hour % 12 == 0 ? 12 : hour % 12)} {(hour < 12 ? "am" : "pm")}";
    }
}
