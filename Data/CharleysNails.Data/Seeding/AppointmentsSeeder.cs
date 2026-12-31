// Data/CharleysNails.Data/Seeding/AppointmentsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds a balanced set of appointments so that every seeded customer has one
    /// past and one future appointment for each available service, each with a
    /// realistic workflow status (terminal statuses for past bookings, active
    /// statuses for upcoming ones). Also seeds completed visits across the past
    /// twelve months, so the staff dashboard's charts and totals are populated
    /// on a fresh database.
    /// </summary>
    public class AppointmentsSeeder : ISeeder
    {
        private const int DaysPerWeek = 7;
        private const int HistoryDayStep = 3;
        private const int HistoryFirstDay = 2;
        private const int HistoryNailArtModulo = 3;
        private const int NailArtRemainder = 0;
        private const int NailArtModulo = 2;
        private const int RequiredCustomerCount = 3;
        private const int RequiredServiceCount = 4;
        private const int RequiredStatusCount = 6;

        private static readonly string[] CustomerEmails =
        {
            "sam.patel@example.com",
            "casey.customer@example.com",
            "jordan.lee@example.com",
        };

        /// <summary>
        /// Terminal, realistic statuses applied to past appointments — mostly
        /// completed, with the occasional cancelled, declined or no-show booking mixed in.
        /// </summary>
        private static readonly string[] PastStatusCycle =
        {
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Cancelled,
            GlobalConstants.AppointmentStatuses.NoShow,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Declined,
            GlobalConstants.AppointmentStatuses.Completed,
        };

        /// <summary>
        /// Non-terminal statuses applied to future appointments — an alternating
        /// mix of pending requests and confirmed bookings.
        /// </summary>
        private static readonly string[] FutureStatusCycle =
        {
            GlobalConstants.AppointmentStatuses.Pending,
            GlobalConstants.AppointmentStatuses.Confirmed,
        };

        /// <summary>
        /// Number of completed visits seeded per month, indexed by how many months
        /// back the month is (0 is the current month). The counts grow towards the
        /// present so the dashboard charts show a business picking up.
        /// </summary>
        private static readonly int[] HistoryCountsByMonthsBack =
        {
            5, 8, 6, 7, 5, 6, 4, 5, 4, 3, 3, 2, 2,
        };

        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Appointments.Any())
            {
                return;
            }

            var userIdByEmail = await dbContext.Users
                .Where(x => x.Email != null && CustomerEmails.Contains(x.Email))
                .ToDictionaryAsync(x => x.Email!, x => x.Id);

            if (userIdByEmail.Count < RequiredCustomerCount)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: one or more seeded customer accounts were not found.");
            }

            var services = await dbContext.Services
                .OrderBy(x => x.Id)
                .Select(x => new { x.Id, x.Price })
                .Take(RequiredServiceCount)
                .ToListAsync();

            if (services.Count < RequiredServiceCount)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: insufficient seeded services found.");
            }

            var statusIdsByName = await dbContext.AppointmentStatuses
                .ToDictionaryAsync(x => x.Name, x => x.Id);

            if (statusIdsByName.Count < RequiredStatusCount)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: required appointment statuses were not found.");
            }

            var now = (serviceProvider.GetService<TimeProvider>() ?? TimeProvider.System).GetUtcNow();
            var firstOpenDay = GetOpenDay(now);
            var appointments = new List<Appointment>();
            var pastIndex = 0;
            var futureIndex = 0;

            // Every customer gets one past and one future appointment per service:
            // 3 customers x 4 services x 2 = 24 appointments.
            foreach (var email in CustomerEmails)
            {
                var userId = userIdByEmail[email];

                foreach (var service in services)
                {
                    // Past appointment: each successive one lands a week earlier,
                    // spreading the history back over the preceding weeks.
                    var pastStatusName = PastStatusCycle[pastIndex % PastStatusCycle.Length];
                    var pastWeeksBack = pastIndex + 1;

                    appointments.Add(new Appointment
                    {
                        AppointmentStatusId = statusIdsByName[pastStatusName],
                        HasNailArt = pastIndex % NailArtModulo == NailArtRemainder,
                        PriceAtBooking = service.Price,
                        ScheduledFor = BuildAppointmentTime(
                            GetOpenDay(firstOpenDay.AddDays(-pastWeeksBack * DaysPerWeek))),
                        ServiceId = service.Id,
                        UserId = userId,
                    });

                    pastIndex++;

                    // Future appointment: each successive one lands a week later,
                    // spreading bookings out over the coming weeks.
                    var futureStatusName = FutureStatusCycle[futureIndex % FutureStatusCycle.Length];
                    var futureWeeksAhead = futureIndex + 1;

                    appointments.Add(new Appointment
                    {
                        AppointmentStatusId = statusIdsByName[futureStatusName],
                        HasNailArt = futureIndex % NailArtModulo != NailArtRemainder,
                        PriceAtBooking = service.Price,
                        ScheduledFor = BuildAppointmentTime(
                            GetOpenDay(firstOpenDay.AddDays(futureWeeksAhead * DaysPerWeek))),
                        ServiceId = service.Id,
                        UserId = userId,
                    });

                    futureIndex++;
                }
            }

            // History for the dashboard: completed visits on separate days in each of the
            // past twelve months, and on the days of this month that have already passed.
            // A day that is closed or already has an appointment is swapped for the next free one.
            var completedStatusId = statusIdsByName[GlobalConstants.AppointmentStatuses.Completed];
            var bookedDates = appointments.Select(x => x.ScheduledFor.Date).ToHashSet();
            var currentMonthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

            // The UTC date can be a day ahead of the salon's, so stop at the day before it.
            var lastPastDay = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero).AddDays(-1);

            for (var monthsBack = 0; monthsBack < HistoryCountsByMonthsBack.Length; monthsBack++)
            {
                var monthStart = currentMonthStart.AddMonths(-monthsBack);

                for (var visit = 0; visit < HistoryCountsByMonthsBack[monthsBack]; visit++)
                {
                    var day = monthStart.AddDays(HistoryFirstDay - 1 + (visit * HistoryDayStep));
                    while (!IsOpen(day) || bookedDates.Contains(day.Date))
                    {
                        day = day.AddDays(1);
                    }

                    if (day > lastPastDay)
                    {
                        break;
                    }

                    bookedDates.Add(day.Date);

                    var service = services[((monthsBack * 2) + visit) % services.Count];

                    appointments.Add(new Appointment
                    {
                        AppointmentStatusId = completedStatusId,
                        HasNailArt = visit % HistoryNailArtModulo == NailArtRemainder,
                        PriceAtBooking = service.Price,
                        ScheduledFor = BuildAppointmentTime(day),
                        ServiceId = service.Id,
                        UserId = userIdByEmail[CustomerEmails[(monthsBack + visit) % CustomerEmails.Length]],
                    });
                }
            }

            await dbContext.Appointments.AddRangeAsync(appointments);
            await dbContext.SaveChangesAsync();
        }

        private static bool IsOpen(DateTimeOffset day)
            => GlobalConstants.AppointmentSettings.GetOpeningHours(DateOnly.FromDateTime(day.DateTime)) != null;

        /// <summary>
        /// Gets the day itself, or the next open day if the salon is closed. That is at most a few days
        /// later, so appointments a week apart stay on separate days.
        /// </summary>
        private static DateTimeOffset GetOpenDay(DateTimeOffset day)
        {
            while (!IsOpen(day))
            {
                day = day.AddDays(1);
            }

            return day;
        }

        /// <summary>
        /// Places an appointment at opening time on the given day. Every service, with or without
        /// nail art, then finishes before closing time.
        /// </summary>
        /// <param name="day">The day the appointment falls on.</param>
        /// <returns>The opening time on that day.</returns>
        private static DateTimeOffset BuildAppointmentTime(DateTimeOffset day)
        {
            var openingHour = GlobalConstants.AppointmentSettings.GetOpeningHours(DateOnly.FromDateTime(day.DateTime))!.Value.Open;

            return new DateTimeOffset(day.Year, day.Month, day.Day, openingHour, 0, 0, TimeSpan.Zero);
        }
    }
}
