// CharleysNails.Data.Seeding.AppointmentsSeeder //
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds realistic appointments for the seeded customer accounts.
    /// Appointments reference SalonServiceId because SalonService identifies
    /// the salon-service pairing, price, and availability.
    /// </summary>
    public class AppointmentsSeeder : ISeeder
    {
        private const int RequiredCustomerCount = 3;
        private const int RequiredSalonServiceCount = 4;
        private const int WeeksToSeed = 50;
        private const int DaysPerWeek = 7;
        private const int AppointmentsPerSeededWeek = 3;
        private const int WeekendSlotPatternMultiplier = 2;
        private const int WeekdaySlotPatternMultiplier = 7;
        private const int HalfHourSlotsPerHour = 2;
        private const int MinuteZero = 0;
        private const int SecondZero = 0;
        private const int AppointmentConfirmedModulo = 5;
        private const int AppointmentNailArtRemainder = 2;
        private const int ServiceCycleModulo = 10;
        private const int CustomerCycleModulo = 3;
        private const int SeedAnchorYear = 2026;
        private const int SeedAnchorMonth = 5;
        private const int SeedAnchorDay = 26;
        private const int SeedAnchorHour = 20;
        private const int DaysBackForHistoricalSeedData = 350;
        private const int FutureAppointmentHour = 17;

        private static readonly int[] ServiceCycle = { 0, 0, 0, 0, 1, 1, 1, 2, 2, 3 };

        private static readonly int[] SeededDayOffsets = { 2, 4, 6 };

        private static readonly int[] UpcomingDayOffsets = { 7, 14, 21, 28 };

        private static readonly string[] CustomerEmails =
        {
            "sam.patel@example.com",
            "casey.customer@example.com",
            "jordan.lee@example.com",
        };

        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Appointments.Any())
            {
                return;
            }

            var salonId = await dbContext.Salons
                .Where(x => x.Id.StartsWith(GlobalConstants.SeededDataCounts.SeededSalonIdPrefix))
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (salonId == null)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: no seeded salon found — SalonsSeeder must run first.");
            }

            var userIdByEmail = await dbContext.Users
                .Where(x => CustomerEmails.Contains(x.Email))
                .ToDictionaryAsync(x => x.Email, x => x.Id);

            if (userIdByEmail.Count < RequiredCustomerCount)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: one or more seeded customer accounts not found — AccountsSeeder must run first.");
            }

            var salonServiceIds = await dbContext.SalonServices
                .Where(x => x.SalonId == salonId)
                .OrderBy(x => x.ServiceId)
                .Select(x => x.Id)
                .Take(RequiredSalonServiceCount)
                .ToListAsync();

            if (salonServiceIds.Count < RequiredSalonServiceCount)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: fewer than required salon services found — SalonServicesSeeder must run first.");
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
                    var appointmentTime = BuildSeededAppointmentTime(appointmentDay, week, slot);

                    appointments.Add(new Appointment
                    {
                        Id = Guid.NewGuid().ToString(),
                        DateTime = appointmentTime,
                        UserId = customers[appointmentIndex % CustomerCycleModulo],
                        SalonServiceId = salonServiceIds[ServiceCycle[appointmentIndex % ServiceCycleModulo]],
                        Confirmed = true,
                        HasNailArt = appointmentIndex % AppointmentConfirmedModulo == AppointmentNailArtRemainder,
                        IsSalonRatedByTheUser = false,
                    });

                    appointmentIndex++;
                }
            }

            foreach (var daysAhead in UpcomingDayOffsets)
            {
                var future = anchor.AddDays(daysAhead);

                var appointmentTime = new DateTimeOffset(
                    future.Year,
                    future.Month,
                    future.Day,
                    FutureAppointmentHour,
                    MinuteZero,
                    SecondZero,
                    TimeSpan.Zero);

                appointments.Add(new Appointment
                {
                    Id = Guid.NewGuid().ToString(),
                    DateTime = appointmentTime,
                    UserId = customers[appointmentIndex % CustomerCycleModulo],
                    SalonServiceId = salonServiceIds[ServiceCycle[appointmentIndex % ServiceCycleModulo]],
                    Confirmed = null,
                    HasNailArt = false,
                    IsSalonRatedByTheUser = false,
                });

                appointmentIndex++;
            }

            await dbContext.AddRangeAsync(appointments);
        }

        private static DateTimeOffset BuildSeededAppointmentTime(DateTimeOffset appointmentDay, int week, int slot)
        {
            var isWeekend = appointmentDay.DayOfWeek == DayOfWeek.Saturday
                            || appointmentDay.DayOfWeek == DayOfWeek.Sunday;

            if (isWeekend)
            {
                var slotIndex = ((week * WeekendSlotPatternMultiplier) + slot)
                                % GlobalConstants.SeededDataCounts.WeekendAppointmentSlotCount;

                return BuildAppointmentTime(
                    appointmentDay,
                    GlobalConstants.AppointmentSettings.WeekendOpeningHour,
                    slotIndex);
            }

            var weekdaySlotIndex = (week + (slot * WeekdaySlotPatternMultiplier))
                                   % GlobalConstants.SeededDataCounts.WeekdayAppointmentSlotCount;

            return BuildAppointmentTime(
                appointmentDay,
                GlobalConstants.AppointmentSettings.WeekdayOpeningHour,
                weekdaySlotIndex);
        }

        private static DateTimeOffset BuildAppointmentTime(
            DateTimeOffset appointmentDay,
            int openingHour,
            int slotIndex)
            => new (
                appointmentDay.Year,
                appointmentDay.Month,
                appointmentDay.Day,
                openingHour + (slotIndex / HalfHourSlotsPerHour),
                (slotIndex % HalfHourSlotsPerHour) * GlobalConstants.AppointmentSettings.NailArtExtraDurationMinutes,
                SecondZero,
                TimeSpan.Zero);
    }
}
