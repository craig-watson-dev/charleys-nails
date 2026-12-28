// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/AvailabilityServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AvailabilityServiceTests : BaseServiceTests
    {
        private static readonly DateOnly Monday = new(2026, 5, 25);
        private static readonly DateOnly Saturday = new(2026, 5, 23);

        private IAvailabilityService Service =>
            this.ServiceProvider.GetRequiredService<IAvailabilityService>();

        /*
         * These tests verify empty-day availability.
         * Availability is now based directly on Services and Appointments.
         * The removed SalonService join entity is no longer part of the test setup.
         */

        [Fact]
        public async Task EmptyWeekday_30MinService_Returns8Slots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayStandardSlotCount, slots.Count);
            Assert.Equal(CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour), slots[0]);
            Assert.Equal(
                CreateDateTime(
                    Monday,
                    GlobalConstants.AppointmentSettings.WeekdayLastStandardSlotHour,
                    GlobalConstants.AppointmentSettings.LastStandardSlotMinute),
                slots[^1]);
        }

        [Fact]
        public async Task EmptyWeekend_30MinService_Returns16Slots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.Equal(GlobalConstants.AppointmentSettings.WeekendStandardSlotCount, slots.Count);
            Assert.Equal(CreateDateTime(Saturday, GlobalConstants.AppointmentSettings.WeekendOpeningHour), slots[0]);
            Assert.Equal(
                CreateDateTime(
                    Saturday,
                    GlobalConstants.AppointmentSettings.WeekendLastStandardSlotHour,
                    GlobalConstants.AppointmentSettings.LastStandardSlotMinute),
                slots[^1]);
        }

        [Fact]
        public async Task EmptyWeekday_90MinService_Returns6Slots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 90);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(6, slots.Count);
            Assert.Equal(CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 18, 30), slots[^1]);
        }

        /*
         * These tests verify that existing appointments block availability correctly.
         * Existing appointments now reference ServiceId directly.
         */

        [Fact]
        public async Task SingleApptCoversEntireDay_ReturnsEmpty()
        {
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 240);

            await this.SeedAppointmentAsync(
                CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour),
                existingServiceId);

            var requestedServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task OneApptAtOpen_BlocksFirstTwoSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            await this.SeedAppointmentAsync(
                CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour),
                serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(6, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 17), slots[0]);
            Assert.Equal(
                CreateDateTime(
                    Monday,
                    GlobalConstants.AppointmentSettings.WeekdayLastStandardSlotHour,
                    GlobalConstants.AppointmentSettings.LastStandardSlotMinute),
                slots[^1]);
        }

        [Fact]
        public async Task TwoApptsMidDay_BlocksMiddleSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17), serviceId);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17, 30), serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(4, slots.Count);
            Assert.Contains(CreateDateTime(Monday, 16), slots);
            Assert.DoesNotContain(CreateDateTime(Monday, 16, 30), slots);
            Assert.DoesNotContain(CreateDateTime(Monday, 17), slots);
            Assert.DoesNotContain(CreateDateTime(Monday, 17, 30), slots);
            Assert.DoesNotContain(CreateDateTime(Monday, 18), slots);
            Assert.Contains(CreateDateTime(Monday, 18, 30), slots);
        }

        // A booking at 5:30 pm needs 10 minutes free before it, so a 4:30 pm visit may last at
        // most 50 minutes. Nail art adds 30.
        [Theory]
        [InlineData(50, false, true)]
        [InlineData(51, false, false)]
        [InlineData(60, false, false)]
        [InlineData(20, true, true)]
        [InlineData(30, true, false)]
        public async Task SlotBeforeABooking_NeedsTheBuffer(int durationMinutes, bool hasNailArt, bool isOffered)
        {
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17, 30), existingServiceId);
            var serviceId = await this.SeedServiceAsync(durationMinutes);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId, hasNailArt);

            Assert.Equal(isOffered, slots.Contains(CreateDateTime(Monday, 16, 30)));
        }

        /*
         * These tests verify service-duration boundary behavior.
         */

        [Fact]
        public async Task FirstSlotIsExactlyAtOpen_Weekday()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayOpeningHour, slots[0].Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots[0].Minute);
        }

        [Fact]
        public async Task ServiceFillsWindowExactly_ReturnsOneSlot()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 240);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Single(slots);
            Assert.Equal(CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour), slots[0]);
        }

        [Fact]
        public async Task ServiceOneMinuteOverClose_ReturnsEmpty()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 241);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ServiceLongerThanWeekdayWindow_ReturnsEmpty()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 300);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ServiceLongerThanWeekendWindow_ReturnsEmpty()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 500);

            var slots = await this.Service.GetAvailableSlotsAsync(Saturday, serviceId);

            Assert.Empty(slots);
        }

        /*
         * These tests verify nail-art duration behavior.
         * Nail art is stored directly on Appointment.HasNailArt.
         */

        [Fact]
        public async Task NailArt_ReducesAvailableSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(
                Monday,
                serviceId,
                hasNailArt: true)).ToList();

            Assert.Equal(7, slots.Count);
            Assert.Equal(CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 19), slots[^1]);
        }

        [Fact]
        public async Task ExistingApptWithNailArt_CorrectlyBlocksLonger()
        {
            var existingServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            await this.SeedAppointmentAsync(
                CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour),
                existingServiceId,
                hasNailArt: true);

            var requestedServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            Assert.Equal(5, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 17, 30), slots[0]);
            Assert.Equal(
                CreateDateTime(
                    Monday,
                    GlobalConstants.AppointmentSettings.WeekdayLastStandardSlotHour,
                    GlobalConstants.AppointmentSettings.LastStandardSlotMinute),
                slots[^1]);
        }

        /*
         * These tests verify configured business-hour windows.
         */

        [Fact]
        public async Task WeekdaySlots_StartAt4PMAndEndAt730PM()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayOpeningHour, slots.First().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots.First().Minute);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayLastStandardSlotHour, slots.Last().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.LastStandardSlotMinute, slots.Last().Minute);
        }

        [Fact]
        public async Task WeekendSlots_StartAt10AMAndEndAt530PM()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekendOpeningHour, slots.First().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots.First().Minute);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekendLastStandardSlotHour, slots.Last().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.LastStandardSlotMinute, slots.Last().Minute);
        }

        /*
         * These tests verify special availability cases.
         */

        [Fact]
        public async Task UnknownServiceId_ReturnsEmpty()
        {
            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId: 9999);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ApptOnDifferentDay_DoesNotAffectTodaysSlots()
        {
            var tuesday = Monday.AddDays(1);
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 240);

            await this.SeedAppointmentAsync(
                CreateDateTime(tuesday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour),
                existingServiceId);

            var requestedServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayStandardSlotCount, slots.Count);
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Cancelled)]
        [InlineData(GlobalConstants.AppointmentStatuses.Declined)]
        public async Task CancelledOrDeclinedAppt_DoesNotBlockSlot(string statusName)
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var openingSlot = CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour);

            await this.SeedAppointmentAsync(openingSlot, serviceId, statusName: statusName);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Contains(openingSlot, slots);
            Assert.Equal(GlobalConstants.AppointmentSettings.WeekdayStandardSlotCount, slots.Count);
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Pending)]
        [InlineData(GlobalConstants.AppointmentStatuses.Confirmed)]
        [InlineData(GlobalConstants.AppointmentStatuses.Completed)]
        public async Task ActiveAppt_StillBlocksSlot(string statusName)
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var openingSlot = CreateDateTime(Monday, GlobalConstants.AppointmentSettings.WeekdayOpeningHour);

            await this.SeedAppointmentAsync(openingSlot, serviceId, statusName: statusName);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.DoesNotContain(openingSlot, slots);
        }

        [Fact]
        public async Task AfterBooking_SlotIsRemovedFromAvailableSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var before = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.Equal(GlobalConstants.AppointmentSettings.WeekendStandardSlotCount, before.Count);

            var bookedSlot = before[0];

            await this.SeedAppointmentAsync(bookedSlot, serviceId);

            var after = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.DoesNotContain(bookedSlot, after);
            Assert.Equal(14, after.Count);
        }

        [Fact]
        public async Task PastDate_ReturnsNoSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = await this.Service.GetAvailableSlotsAsync(new DateOnly(2025, 1, 1), serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task Today_ReturnsOnlyFutureSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var fakeClock = this.ServiceProvider.GetRequiredService<ISystemClock>();
            var today = DateOnly.FromDateTime(fakeClock.NowFakeUtc().DateTime);

            var slots = (await this.Service.GetAvailableSlotsAsync(today, serviceId)).ToList();

            Assert.All(slots, slot => Assert.True(slot > fakeClock.NowFakeUtc()));
        }

        /*
         * Test helpers.
         */

        private static DateTimeOffset CreateDateTime(
            DateOnly date,
            int hour,
            int minute = GlobalConstants.AppointmentSettings.DefaultMinute)
            => new(
                date.Year,
                date.Month,
                date.Day,
                hour,
                minute,
                GlobalConstants.AppointmentSettings.DefaultSecond,
                TimeSpan.Zero);

        private async Task<int> SeedServiceAsync(int durationMinutes)
        {
            var service = new Service
            {
                Name = "Test Service",
                Description = "Test description",
                DurationMinutes = durationMinutes,
                IsAvailable = true,
            };

            await this.DbContext.Services.AddAsync(service);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(service).State = EntityState.Detached;

            return service.Id;
        }

        private async Task SeedAppointmentAsync(
            DateTimeOffset scheduledFor,
            int serviceId,
            bool hasNailArt = false,
            string statusName = GlobalConstants.AppointmentStatuses.Confirmed)
        {
            var appointmentStatusId = await this.EnsureStatusAsync(statusName);

            var appointment = new Appointment
            {
                ScheduledFor = scheduledFor,
                UserId = Guid.NewGuid().ToString(),
                ServiceId = serviceId,
                HasNailArt = hasNailArt,
                AppointmentStatusId = appointmentStatusId,
            };

            await this.DbContext.Appointments.AddAsync(appointment);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(appointment).State = EntityState.Detached;
        }

        private async Task<int> EnsureStatusAsync(string statusName)
        {
            var existing = await this.DbContext.AppointmentStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == statusName);

            if (existing != null)
            {
                return existing.Id;
            }

            var status = new AppointmentStatus { Name = statusName };

            await this.DbContext.AppointmentStatuses.AddAsync(status);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(status).State = EntityState.Detached;

            return status.Id;
        }
    }
}
