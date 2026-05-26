namespace BeautyBooking.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds ~154 realistic appointments spanning the past 12 months for the three demo customer accounts.
    /// Times are stored as fake-UTC (Pacific wall-clock labeled +00:00), matching the PacificClock convention.
    /// Idempotent: skips entirely if any appointment row already exists.
    /// </summary>
    public class AppointmentsSeeder : ISeeder
    {
        // Service distribution cycle (10 slots): 40% Manicure, 30% Gel Manicure, 20% Pedicure, 10% Gel Pedicure
        private static readonly int[] ServiceCycle = { 0, 0, 0, 0, 1, 1, 1, 2, 2, 3 };

        // Customer emails in round-robin order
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

            // Ordered by Id so index 0=Manicure, 1=Gel Manicure, 2=Pedicure, 3=Gel Pedicure
            var serviceIds = await dbContext.Services
                .OrderBy(x => x.Id)
                .Select(x => x.Id)
                .Take(4)
                .ToListAsync();

            if (serviceIds.Count < 4)
            {
                throw new InvalidOperationException(
                    "AppointmentsSeeder: fewer than 4 services found — ServicesSeeder must run first.");
            }

            var customers = new[]
            {
                userIdByEmail["sam.patel@example.com"],
                userIdByEmail["casey.customer@example.com"],
                userIdByEmail["jordan.lee@example.com"],
            };

            // Anchor = 2026-05-26 20:00 fake-UTC; fixed so the dataset is reproducible on every fresh seed
            var anchor = new DateTimeOffset(2026, 5, 26, 20, 0, 0, TimeSpan.Zero);
            var startDate = anchor.AddDays(-350); // ~50 weeks back

            var appointments = new List<Appointment>();
            int apptIndex = 0;

            // ── 150 past appointments: 50 weeks × 3 per week ──────────────────────────
            for (int week = 0; week < 50; week++)
            {
                var weekBase = startDate.AddDays(week * 7);

                // Slot 0 → +2 days (Tue-ish), Slot 1 → +4 days (Thu-ish), Slot 2 → +6 days (Sat-ish)
                int[] dayOffsets = { 2, 4, 6 };

                for (int slot = 0; slot < 3; slot++)
                {
                    var apptDay = weekBase.AddDays(dayOffsets[slot]);
                    bool isWeekend = apptDay.DayOfWeek == DayOfWeek.Saturday
                                  || apptDay.DayOfWeek == DayOfWeek.Sunday;

                    DateTimeOffset apptTime;
                    if (isWeekend)
                    {
                        // 16 half-hour slots: 10:00–17:30
                        int slotIndex = (week * 2 + slot) % 16;
                        apptTime = new DateTimeOffset(apptDay.Year, apptDay.Month, apptDay.Day, 10 + slotIndex / 2, (slotIndex % 2) * 30, 0, TimeSpan.Zero);
                    }
                    else
                    {
                        // 8 half-hour slots: 16:00–19:30
                        int slotIndex = (week + slot * 7) % 8;
                        apptTime = new DateTimeOffset(apptDay.Year, apptDay.Month, apptDay.Day, 16 + slotIndex / 2, (slotIndex % 2) * 30, 0, TimeSpan.Zero);
                    }

                    appointments.Add(new Appointment
                    {
                        Id = Guid.NewGuid().ToString(),
                        DateTime = apptTime,
                        UserId = customers[apptIndex % 3],
                        SalonId = salonId,
                        ServiceId = serviceIds[ServiceCycle[apptIndex % 10]],
                        Confirmed = true,
                        HasNailArt = apptIndex % 5 == 2,   // 20%
                        IsSalonRatedByTheUser = false,
                    });

                    apptIndex++;
                }
            }

            // ── 4 upcoming pending appointments ───────────────────────────────────────
            int[] upcomingDayOffsets = { 7, 14, 21, 28 };
            foreach (var daysAhead in upcomingDayOffsets)
            {
                var future = anchor.AddDays(daysAhead);
                var apptTime = new DateTimeOffset(future.Year, future.Month, future.Day, 17, 0, 0, TimeSpan.Zero);

                appointments.Add(new Appointment
                {
                    Id = Guid.NewGuid().ToString(),
                    DateTime = apptTime,
                    UserId = customers[apptIndex % 3],
                    SalonId = salonId,
                    ServiceId = serviceIds[ServiceCycle[apptIndex % 10]],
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
