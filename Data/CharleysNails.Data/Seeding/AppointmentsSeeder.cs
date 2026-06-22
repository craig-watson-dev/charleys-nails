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

    /// <summary>
    /// Seeds historical and upcoming appointments for the seeded customer accounts.
    /// </summary>
    public class AppointmentsSeeder : ISeeder
    {
        private const int AppointmentsPerSeededWeek = 3;
        private const int CustomerCycleModulo = 3;
        private const int DaysBackForHistoricalSeedData = 350;
        private const int DaysPerWeek = 7;
        private const int FutureAppointmentHour = 17;
        private const int HalfHourSlotsPerHour = 2;
        private const int HistoricalStatusCycleModulo = 10;
        private const int MinuteZero = 0;
        private const int NailArtModulo = 5;
        private const int NailArtRemainder = 2;
        private const int RequiredCustomerCount = 3;
        private const int RequiredServiceCount = 4;
        private const int RequiredStatusCount = 5;
        private const int SecondZero = 0;
        private const int SeedAnchorDay = 26;
        private const int SeedAnchorHour = 20;
        private const int SeedAnchorMonth = 5;
        private const int SeedAnchorYear = 2026;
        private const int ServiceCycleModulo = 10;
        private const int WeekdaySlotPatternMultiplier = 7;
        private const int WeeksToSeed = 50;
        private const int WeekendSlotPatternMultiplier = 2;

        private static readonly string[] CustomerEmails =
        {
            "sam.patel@example.com",
            "casey.customer@example.com",
            "jordan.lee@example.com",
        };

        private static readonly string[] HistoricalStatusCycle =
        {
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Completed,
            GlobalConstants.AppointmentStatuses.Confirmed,
            GlobalConstants.AppointmentStatuses.Cancelled,
            GlobalConstants.AppointmentStatuses.Declined,
            GlobalConstants.AppointmentStatuses.Completed,
        };

        private static readonly int[] SeededDayOffsets = { 2, 4, 6 };

        private static readonly int[] ServiceCycle = { 0, 0, 0, 0, 1, 1, 1, 2, 2, 3 };

        private static readonly string[] UpcomingStatusCycle =
        {
            GlobalConstants.AppointmentStatuses.Pending,
            GlobalConstants.AppointmentStatuses.Confirmed,
            GlobalConstants.AppointmentStatuses.Pending,
            GlobalConstants.AppointmentStatuses.Confirmed,
        };

        private static readonly int[] UpcomingDayOffsets = { 7, 14, 21, 28 };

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

            var customers = new[]
            {
                userIdByEmail[CustomerEmails[0]],
                userIdByEmail[CustomerEmails[1]],
                userIdByEmail[CustomerEmails[2]],
            };

            var anchor = new DateTimeOffset(
                SeedAnchorYear,
                SeedAnchorMonth,
                SeedAnchorDay,
                SeedAnchorHour,
                MinuteZero,
                SecondZero,
                TimeSpan.Zero);

            var startDate = anchor.AddDays(-DaysBackForHistoricalSeedData);

            var appointments = new List<Appointment>();
            var appointmentIndex = 0;

            for (var week = 0; week < WeeksToSeed; week++)
            {
                var weekBase = startDate.AddDays(week * DaysPerWeek);

                for (var slot = 0; slot < AppointmentsPerSeededWeek; slot++)
                {
                    var appointmentDay = weekBase.AddDays(SeededDayOffsets[slot]);
                    var statusName = HistoricalStatusCycle[appointmentIndex % HistoricalStatusCycleModulo];
                    var service = services[ServiceCycle[appointmentIndex % ServiceCycleModulo]];

                    appointments.Add(new Appointment
                    {
                        AppointmentStatusId = statusIdsByName[statusName],
                        HasNailArt = appointmentIndex % NailArtModulo == NailArtRemainder,
                        PriceAtBooking = service.Price,
                        ScheduledFor = BuildSeededAppointmentTime(appointmentDay, week, slot),
                        ServiceId = service.Id,
                        UserId = customers[appointmentIndex % CustomerCycleModulo],
                    });

                    appointmentIndex++;
                }
            }

            for (var index = 0; index < UpcomingDayOffsets.Length; index++)
            {
                var future = anchor.AddDays(UpcomingDayOffsets[index]);
                var statusName = UpcomingStatusCycle[index];
                var service = services[ServiceCycle[appointmentIndex % ServiceCycleModulo]];

                appointments.Add(new Appointment
                {
                    AppointmentStatusId = statusIdsByName[statusName],
                    HasNailArt = index % 2 == 0,
                    PriceAtBooking = service.Price,
                    ScheduledFor = new DateTimeOffset(
                        future.Year,
                        future.Month,
                        future.Day,
                        FutureAppointmentHour,
                        MinuteZero,
                        SecondZero,
                        TimeSpan.Zero),
                    ServiceId = service.Id,
                    UserId = customers[appointmentIndex % CustomerCycleModulo],
                });

                appointmentIndex++;
            }

            await dbContext.Appointments.AddRangeAsync(appointments);
        }

        /// <summary>
        /// Builds a seeded appointment time using weekday and weekend scheduling patterns.
        /// </summary>
        private static DateTimeOffset BuildSeededAppointmentTime(
            DateTimeOffset appointmentDay,
            int week,
            int slot)
        {
            var isWeekend =
                appointmentDay.DayOfWeek == DayOfWeek.Saturday ||
                appointmentDay.DayOfWeek == DayOfWeek.Sunday;

            if (isWeekend)
            {
                var slotIndex =
                    ((week * WeekendSlotPatternMultiplier) + slot) %
                    GlobalConstants.SeededDataCounts.WeekendAppointmentSlotCount;

                return BuildAppointmentTime(
                    appointmentDay,
                    GlobalConstants.AppointmentSettings.WeekendOpeningHour,
                    slotIndex);
            }

            var weekdaySlotIndex =
                (week + (slot * WeekdaySlotPatternMultiplier)) %
                GlobalConstants.SeededDataCounts.WeekdayAppointmentSlotCount;

            return BuildAppointmentTime(
                appointmentDay,
                GlobalConstants.AppointmentSettings.WeekdayOpeningHour,
                weekdaySlotIndex);
        }

        /// <summary>
        /// Builds an appointment time from a day, opening hour, and slot index.
        /// </summary>
        private static DateTimeOffset BuildAppointmentTime(
            DateTimeOffset appointmentDay,
            int openingHour,
            int slotIndex)
            => new(
                appointmentDay.Year,
                appointmentDay.Month,
                appointmentDay.Day,
                openingHour + (slotIndex / HalfHourSlotsPerHour),
                (slotIndex % HalfHourSlotsPerHour) * GlobalConstants.AppointmentSettings.NailArtExtraDurationMinutes,
                SecondZero,
                TimeSpan.Zero);
    }
}
