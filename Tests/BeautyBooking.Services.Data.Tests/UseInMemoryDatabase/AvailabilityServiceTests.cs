namespace BeautyBooking.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Availability;
    using BeautyBooking.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AvailabilityServiceTests : BaseServiceTests
    {
        // Fixed test dates. 2026-05-25 is a Monday; 2026-05-23 is a Saturday.
        private static readonly DateOnly Monday = new DateOnly(2026, 5, 25);
        private static readonly DateOnly Saturday = new DateOnly(2026, 5, 23);

        private IAvailabilityService Service =>
            this.ServiceProvider.GetRequiredService<IAvailabilityService>();

        // ── Group A: Empty day ────────────────────────────────────────────────
        [Fact]
        public async Task EmptyWeekday_30MinService_Returns8Slots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            // Weekday 4 PM–8 PM, 30-min service: 16:00..19:30, step 30 min.
            Assert.Equal(8, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 19, 30, 0, TimeSpan.Zero), slots[7]);
        }

        [Fact]
        public async Task EmptyWeekend_30MinService_Returns16Slots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            // Weekend 10 AM–6 PM, 30-min service: 10:00..17:30, step 30 min.
            Assert.Equal(16, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 23, 10, 0, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 23, 17, 30, 0, TimeSpan.Zero), slots[15]);
        }

        [Fact]
        public async Task EmptyWeekday_90MinService_Returns6Slots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 90);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            // 16:00+90=17:30 through 18:30+90=20:00 (≤ 20:00 ✓); 19:00+90=20:30 ✗.
            Assert.Equal(6, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 18, 30, 0, TimeSpan.Zero), slots[5]);
        }

        // ── Group B: Fully booked ─────────────────────────────────────────────
        [Fact]
        public async Task SingleApptCoversEntireDay_ReturnsEmpty()
        {
            // 240-min service + 10-min buffer = blocks 16:00–20:10, covering all 8 weekday slots.
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 240);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero),
                existingServiceId);

            var requestedServiceId = await this.SeedServiceAsync(durationMinutes: 30);
            var slots = await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId);

            Assert.Empty(slots);
        }

        // ── Group C: Partial day ──────────────────────────────────────────────
        [Fact]
        public async Task OneApptAtOpen_BlocksFirstTwoSlots()
        {
            // 30-min appt at 16:00 + 10-min buffer = blocked 16:00–16:40.
            // 16:00 overlaps directly; 16:30 start (end 17:00) overlaps [16:00, 16:40).
            // 17:00 start (end 17:30) does not overlap [16:00, 16:40). → 6 clear slots.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero),
                serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(6, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 17, 0, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 19, 30, 0, TimeSpan.Zero), slots[5]);
        }

        [Fact]
        public async Task TwoApptsMidDay_BlocksMiddleSlots()
        {
            // Appt 1 at 17:00, 30 min → blocked 17:00–17:40.
            // Appt 2 at 17:30, 30 min → blocked 17:30–18:10.
            // Clear candidates: 16:00, 16:30, 18:30, 19:00, 19:30 = 5 slots.
            // 18:00 start (end 18:30) overlaps appt 2 window [17:30, 18:10). Blocked.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(2026, 5, 25, 17, 0, 0, TimeSpan.Zero),
                serviceId);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(2026, 5, 25, 17, 30, 0, TimeSpan.Zero),
                serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(5, slots.Count);
            Assert.Contains(new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero), slots);
            Assert.Contains(new DateTimeOffset(2026, 5, 25, 16, 30, 0, TimeSpan.Zero), slots);
            Assert.DoesNotContain(new DateTimeOffset(2026, 5, 25, 17, 0, 0, TimeSpan.Zero), slots);
            Assert.DoesNotContain(new DateTimeOffset(2026, 5, 25, 17, 30, 0, TimeSpan.Zero), slots);
            Assert.DoesNotContain(new DateTimeOffset(2026, 5, 25, 18, 0, 0, TimeSpan.Zero), slots);
            Assert.Contains(new DateTimeOffset(2026, 5, 25, 18, 30, 0, TimeSpan.Zero), slots);
        }

        // ── Group D: Start/end edge cases ─────────────────────────────────────
        [Fact]
        public async Task FirstSlotIsExactlyAtOpen_Weekday()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(16, slots[0].Hour);
            Assert.Equal(0, slots[0].Minute);
        }

        [Fact]
        public async Task ServiceFillsWindowExactly_ReturnsOneSlot()
        {
            // 240-min service: 16:00 + 240 = 20:00 = close ✓. 16:30 + 240 = 20:30 > close ✗.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 240);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Single(slots);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero), slots[0]);
        }

        [Fact]
        public async Task ServiceOneMinuteOverClose_ReturnsEmpty()
        {
            // 241-min service: 16:00 + 241 = 20:01 > close ✗. No slots fit.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 241);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        // ── Group E: Nail art add-on ──────────────────────────────────────────
        [Fact]
        public async Task NailArt_ReducesAvailableSlots()
        {
            // 30-min service + 30-min nail art = 60-min request.
            // 19:00 + 60 = 20:00 ✓. 19:30 + 60 = 20:30 ✗. → 7 slots (vs 8 without nail art).
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId, hasNailArt: true)).ToList();

            Assert.Equal(7, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 19, 0, 0, TimeSpan.Zero), slots[6]);
        }

        [Fact]
        public async Task ExistingApptWithNailArt_CorrectlyBlocksLonger()
        {
            // Existing appt: 30-min service + nail art (30 min) + 10-min buffer = blocked 16:00–17:10.
            // 16:00 < 17:10 ✓ → blocked. 16:30 end = 17:00 > 16:00 ✓ → blocked.
            // 17:00 end = 17:30 > 16:00 ✓ but 17:00 < 17:10 ✓ → blocked.
            // 17:30 start: 17:30 < 17:10? No → clear. → 5 slots: 17:30..19:30.
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero),
                existingServiceId,
                hasNailArt: true);

            var requestedServiceId = await this.SeedServiceAsync(durationMinutes: 30);
            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            Assert.Equal(5, slots.Count);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 17, 30, 0, TimeSpan.Zero), slots[0]);
            Assert.Equal(new DateTimeOffset(2026, 5, 25, 19, 30, 0, TimeSpan.Zero), slots[4]);
        }

        // ── Group F: Duration overflows window ────────────────────────────────
        [Fact]
        public async Task ServiceLongerThanWeekdayWindow_ReturnsEmpty()
        {
            // 300 min: 16:00 + 300 = 21:00 > 20:00. No slot fits.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 300);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ServiceLongerThanWeekendWindow_ReturnsEmpty()
        {
            // 500 min: 10:00 + 500 = 18:20 > 18:00. No slot fits on Saturday either.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 500);

            var slots = await this.Service.GetAvailableSlotsAsync(Saturday, serviceId);

            Assert.Empty(slots);
        }

        // ── Group G: Weekday vs weekend hours ─────────────────────────────────
        [Fact]
        public async Task WeekdaySlots_StartAt4PMAndEndAt730PM()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(16, slots.First().Hour);
            Assert.Equal(0, slots.First().Minute);
            Assert.Equal(19, slots.Last().Hour);
            Assert.Equal(30, slots.Last().Minute);
        }

        [Fact]
        public async Task WeekendSlots_StartAt10AMAndEndAt530PM()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(10, slots.First().Hour);
            Assert.Equal(0, slots.First().Minute);
            Assert.Equal(17, slots.Last().Hour);
            Assert.Equal(30, slots.Last().Minute);
        }

        // ── Group H: Unknown service id ───────────────────────────────────────
        [Fact]
        public async Task UnknownServiceId_ReturnsEmpty()
        {
            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId: 9999);

            Assert.Empty(slots);
        }

        // ── Group I: Day boundary guard ───────────────────────────────────────
        [Fact]
        public async Task ApptOnDifferentDay_DoesNotAffectTodaysSlots()
        {
            // A 240-min appointment on TUESDAY (tomorrow) must not block MONDAY's slots.
            // The UTC day-boundary query must exclude it entirely.
            var tuesday = Monday.AddDays(1);
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 240);
            await this.SeedAppointmentAsync(
                new DateTimeOffset(tuesday.Year, tuesday.Month, tuesday.Day, 16, 0, 0, TimeSpan.Zero),
                existingServiceId);

            var requestedServiceId = await this.SeedServiceAsync(durationMinutes: 30);
            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            // Monday must still have all 8 slots available.
            Assert.Equal(8, slots.Count);
        }

        // ── Group J: Double-booking guard foundation ──────────────────────────
        [Fact]
        public async Task AfterBooking_SlotIsRemovedFromAvailableSlots()
        {
            // Verifies the foundation the POST guard relies on: once an appointment exists,
            // GetAvailableSlotsAsync no longer includes that slot.
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var before = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();
            Assert.Equal(16, before.Count);

            // Book the first slot (10:00 AM Saturday) — blocks 10:00–10:40 (30 min + 10 min buffer).
            var bookedSlot = before[0];
            await this.SeedAppointmentAsync(bookedSlot, serviceId);

            var after = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.DoesNotContain(bookedSlot, after);
            Assert.Equal(14, after.Count); // 10:00 and 10:30 both blocked by the buffer window
        }

        // ── Group K: Past-date and today filtering ────────────────────────────
        [Fact]
        public async Task PastDate_ReturnsNoSlots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = await this.Service.GetAvailableSlotsAsync(new DateOnly(2025, 1, 1), serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task Today_ReturnsOnlyFutureSlots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            var fakeClock = this.ServiceProvider.GetRequiredService<ISystemClock>();
            var today = DateOnly.FromDateTime(fakeClock.NowFakeUtc().DateTime);

            var slots = (await this.Service.GetAvailableSlotsAsync(today, serviceId)).ToList();

            Assert.All(slots, s => Assert.True(s > fakeClock.NowFakeUtc()));
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private async Task<int> SeedServiceAsync(int durationMinutes)
        {
            var service = new Service
            {
                Name = "Test Service",
                Description = "Test description",
                DurationMinutes = durationMinutes,
            };

            await this.DbContext.Services.AddAsync(service);
            await this.DbContext.SaveChangesAsync();
            this.DbContext.Entry(service).State = EntityState.Detached;
            return service.Id;
        }

        private async Task SeedAppointmentAsync(
            DateTimeOffset dateTime,
            int serviceId,
            bool hasNailArt = false)
        {
            var salonService = new SalonService
            {
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = serviceId,
                Price = 50,
                Available = true,
            };

            await this.DbContext.SalonServices.AddAsync(salonService);
            await this.DbContext.SaveChangesAsync();

            var appointment = new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = dateTime,
                UserId = Guid.NewGuid().ToString(),
                SalonServiceId = salonService.Id,
                HasNailArt = hasNailArt,
                Confirmed = true,
            };

            await this.DbContext.Appointments.AddAsync(appointment);
            await this.DbContext.SaveChangesAsync();
            this.DbContext.Entry(appointment).State = EntityState.Detached;
        }
    }
}
