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
    /// Seeds realistic appointments for the three demo customer accounts.
    /// Appointments now reference SalonServiceId only, since SalonService already identifies
    /// the salon-service pairing, price, and availability.
    /// </summary>
    public class AppointmentsSeeder : ISeeder
    {
        private static readonly int[] ServiceCycle = { 0, 0, 0, 0, 1, 1, 1, 2, 2, 3 };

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

            if (userIdByEmail.Count < 3)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: one or more demo customer accounts not found — AccountsSeeder must run first.");
            }

            // Load the actual SalonService IDs for the seeded salon.
            // These IDs now fully identify the salon/service pairing.
            var salonServiceIds = await dbContext.SalonServices
                .Where(x => x.SalonId == salonId)
                .OrderBy(x => x.ServiceId)
                .Select(x => x.Id)
                .Take(4)
                .ToListAsync();

            if (salonServiceIds.Count < 4)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: fewer than 4 salon services found — SalonServicesSeeder must run first.");
            }

            var customers = new[]
            {
                userIdByEmail["sam.patel@example.com"],
                userIdByEmail["casey.customer@example.com"],
                userIdByEmail["jordan.lee@example.com"],
            };

            var anchor = new DateTimeOffset(2026, 5, 26, 20, 0, 0, TimeSpan.Zero);
            var startDate = anchor.AddDays(-350);

            var appointments = new List<Appointment>();
            int apptIndex = 0;

            for (int week = 0; week < 50; week++)
            {
                var weekBase = startDate.AddDays(week * 7);
                int[] dayOffsets = { 2, 4, 6 };

                for (int slot = 0; slot < 3; slot++)
                {
                    var apptDay = weekBase.AddDays(dayOffsets[slot]);

                    bool isWeekend = apptDay.DayOfWeek == DayOfWeek.Saturday
                                     || apptDay.DayOfWeek == DayOfWeek.Sunday;

                    DateTimeOffset apptTime;

                    if (isWeekend)
                    {
                        int slotIndex = ((week * 2) + slot) % 16;

                        apptTime = new DateTimeOffset(
                            apptDay.Year,
                            apptDay.Month,
                            apptDay.Day,
                            10 + (slotIndex / 2),
                            (slotIndex % 2) * 30,
                            0,
                            TimeSpan.Zero);
                    }
                    else
                    {
                        int slotIndex = (week + (slot * 7)) % 8;

                        apptTime = new DateTimeOffset(
                            apptDay.Year,
                            apptDay.Month,
                            apptDay.Day,
                            16 + (slotIndex / 2),
                            (slotIndex % 2) * 30,
                            0,
                            TimeSpan.Zero);
                    }

                    appointments.Add(new Appointment
                    {
                        Id = Guid.NewGuid().ToString(),
                        DateTime = apptTime,
                        UserId = customers[apptIndex % 3],

                        // Appointment now references ONLY SalonServiceId.
                        SalonServiceId = salonServiceIds[ServiceCycle[apptIndex % 10]],

                        Confirmed = true,
                        HasNailArt = apptIndex % 5 == 2,
                        IsSalonRatedByTheUser = false,
                    });

                    apptIndex++;
                }
            }

            int[] upcomingDayOffsets = { 7, 14, 21, 28 };

            foreach (var daysAhead in upcomingDayOffsets)
            {
                var future = anchor.AddDays(daysAhead);

                var apptTime = new DateTimeOffset(
                    future.Year,
                    future.Month,
                    future.Day,
                    17,
                    0,
                    0,
                    TimeSpan.Zero);

                appointments.Add(new Appointment
                {
                    Id = Guid.NewGuid().ToString(),
                    DateTime = apptTime,
                    UserId = customers[apptIndex % 3],

                    // Appointment now references ONLY SalonServiceId.
                    SalonServiceId = salonServiceIds[ServiceCycle[apptIndex % 10]],

                    Confirmed = null,
                    HasNailArt = false,
                    IsSalonRatedByTheUser = false,
                });

                apptIndex++;
            }

            await dbContext.AddRangeAsync(appointments);
        }
    }
}
