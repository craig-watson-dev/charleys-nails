// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/AvailabilityServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Tests.Fakes;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AvailabilityServiceTests : BaseServiceTests
    {
        private static readonly DateOnly Monday = new(2026, 5, 25);
        private static readonly DateOnly Saturday = new(2026, 5, 23);
        private static readonly DateOnly Today = new(2026, 5, 22);

        private IAvailabilityService Service =>
            this.ServiceProvider.GetRequiredService<IAvailabilityService>();

        /*
         * These tests verify empty-day availability.
         * Availability is now based directly on Services and Appointments.
         * The removed SalonService join entity is no longer part of the test setup.
         */

        [Fact]
        public async Task EmptyWeekday_30MinService_Returns18Slots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(18, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 10), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 18, 30), slots[^1]);
        }

        [Fact]
        public async Task EmptySaturday_30MinService_Returns16Slots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.Equal(16, slots.Count);
            Assert.Equal(CreateDateTime(Saturday, 10), slots[0]);
            Assert.Equal(CreateDateTime(Saturday, 17, 30), slots[^1]);
        }

        [Fact]
        public async Task EmptyWeekday_90MinService_Returns16Slots()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 90);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(16, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 10), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 17, 30), slots[^1]);
        }

        /*
         * These tests verify that existing appointments block availability correctly.
         * Existing appointments now reference ServiceId directly.
         */

        [Fact]
        public async Task SingleApptCoversEntireDay_ReturnsEmpty()
        {
            var existingServiceId = await this.SeedServiceAsync(durationMinutes: 540);

            await this.SeedAppointmentAsync(
                CreateDateTime(Monday, 10),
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
                CreateDateTime(Monday, 10),
                serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(16, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 11), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 18, 30), slots[^1]);
        }

        [Fact]
        public async Task TwoApptsMidDay_BlocksMiddleSlots()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17), serviceId);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17, 30), serviceId);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Equal(14, slots.Count);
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
            Assert.Equal(10, slots[0].Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots[0].Minute);
        }

        [Fact]
        public async Task ServiceFillsWindowExactly_ReturnsOneSlot()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 540);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Single(slots);
            Assert.Equal(CreateDateTime(Monday, 10), slots[0]);
        }

        [Fact]
        public async Task ServiceOneMinuteOverClose_ReturnsEmpty()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 541);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ServiceLongerThanWeekdayWindow_ReturnsEmpty()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 600);

            var slots = await this.Service.GetAvailableSlotsAsync(Monday, serviceId);

            Assert.Empty(slots);
        }

        [Fact]
        public async Task ServiceLongerThanSaturdayWindow_ReturnsEmpty()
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

            Assert.Equal(17, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 10), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 18), slots[^1]);
        }

        [Fact]
        public async Task ExistingApptWithNailArt_CorrectlyBlocksLonger()
        {
            var existingServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            await this.SeedAppointmentAsync(
                CreateDateTime(Monday, 10),
                existingServiceId,
                hasNailArt: true);

            var requestedServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            Assert.Equal(15, slots.Count);
            Assert.Equal(CreateDateTime(Monday, 11, 30), slots[0]);
            Assert.Equal(CreateDateTime(Monday, 18, 30), slots[^1]);
        }

        /*
         * These tests verify configured business-hour windows.
         */

        [Fact]
        public async Task WeekdaySlots_StartAt10AMAndEndAt630PM()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(10, slots.First().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots.First().Minute);
            Assert.Equal(18, slots.Last().Hour);
            Assert.Equal(30, slots.Last().Minute);
        }

        [Fact]
        public async Task SaturdaySlots_StartAt10AMAndEndAt530PM()
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Saturday, serviceId)).ToList();

            Assert.NotEmpty(slots);
            Assert.Equal(10, slots.First().Hour);
            Assert.Equal(GlobalConstants.AppointmentSettings.DefaultMinute, slots.First().Minute);
            Assert.Equal(17, slots.Last().Hour);
            Assert.Equal(30, slots.Last().Minute);
        }

        /*
         * These tests verify special availability cases.
         */

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Sunday_ReturnsNoSlots(bool hasNailArt)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var slots = await this.Service.GetAvailableSlotsAsync(Saturday.AddDays(1), serviceId, hasNailArt);

            Assert.Empty(slots);
        }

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
                CreateDateTime(tuesday, 10),
                existingServiceId);

            var requestedServiceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, requestedServiceId)).ToList();

            Assert.Equal(18, slots.Count);
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Cancelled)]
        [InlineData(GlobalConstants.AppointmentStatuses.Declined)]
        public async Task CancelledOrDeclinedAppt_DoesNotBlockSlot(string statusName)
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var openingSlot = CreateDateTime(Monday, 10);

            await this.SeedAppointmentAsync(openingSlot, serviceId, statusName: statusName);

            var slots = (await this.Service.GetAvailableSlotsAsync(Monday, serviceId)).ToList();

            Assert.Contains(openingSlot, slots);
            Assert.Equal(18, slots.Count);
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Pending)]
        [InlineData(GlobalConstants.AppointmentStatuses.Confirmed)]
        [InlineData(GlobalConstants.AppointmentStatuses.Completed)]
        [InlineData(GlobalConstants.AppointmentStatuses.NoShow)]
        public async Task ActiveAppt_StillBlocksSlot(string statusName)
        {
            var serviceId = await this.SeedServiceAsync(
                GlobalConstants.AppointmentSettings.SlotGranularityMinutes);

            var openingSlot = CreateDateTime(Monday, 10);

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

            Assert.Equal(16, before.Count);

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
         * These tests verify the days that have free slots. The test clock is Friday 22 May 2026, 00:00.
         */

        [Fact]
        public async Task AvailableDays_IncludeBothEndsAndSkipSundaysAndFullDays()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            var fullDayServiceId = await this.SeedServiceAsync(durationMinutes: 540);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 10), fullDayServiceId);

            var days = await this.Service.GetAvailableDaysAsync(serviceId, false, Saturday, Monday.AddDays(2));

            // Not Sunday, when the salon is closed, or Monday, which is full.
            Assert.Equal([Saturday, Monday.AddDays(1), Monday.AddDays(2)], days);
        }

        [Fact]
        public async Task AvailableDays_LeaveOutPastDays()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var days = await this.Service.GetAvailableDaysAsync(serviceId, false, new DateOnly(2026, 5, 18), Saturday);

            Assert.Equal([Today, Saturday], days);
        }

        // A 540-minute service only just fits a weekday, so nail art leaves no room for it.
        [Theory]
        [InlineData(false, 1)]
        [InlineData(true, 0)]
        public async Task AvailableDays_CountNailArtTime(bool hasNailArt, int expectedDays)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 540);

            var days = await this.Service.GetAvailableDaysAsync(serviceId, hasNailArt, Monday, Monday);

            Assert.Equal(expectedDays, days.Count);
        }

        [Fact]
        public async Task AvailableDays_AreEmptyForAnUnknownServiceOrAReversedRange()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            Assert.Empty(await this.Service.GetAvailableDaysAsync(9999, false, Monday, Monday.AddDays(5)));
            Assert.Empty(await this.Service.GetAvailableDaysAsync(serviceId, false, Monday, Saturday));
        }

        [Fact]
        public async Task AvailableDays_CanReachTheLastDateThereIs()
            => Assert.Empty(await this.Service.GetAvailableDaysAsync(9999, false, DateOnly.MaxValue, DateOnly.MaxValue));

        /*
         * These tests verify statutory holidays.
         */

        [Fact]
        public async Task Holidays_HaveNoSlotsAndAreNotAvailableDays()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            foreach (var (date, name) in BcHolidays.GetForYear(2027))
            {
                Assert.True(!(await this.Service.GetAvailableSlotsAsync(date, serviceId)).Any(), name);
            }

            var days = await this.Service.GetAvailableDaysAsync(serviceId, false, new DateOnly(2027, 6, 30), new DateOnly(2027, 7, 2));
            Assert.Equal([new DateOnly(2027, 6, 30), new DateOnly(2027, 7, 2)], days);
        }

        // Canada Day is within the 60 days that can be searched, and Christmas Day is not.
        [Theory]
        [InlineData("2026-07-01", "Canada Day", "2026-07-02")]
        [InlineData("2026-12-25", "Christmas Day", "2026-12-26")]
        public async Task OpenSlots_OnAHolidayNameItAndTheNextOpenDay(string date, string name, string nextOpenDay)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, DateOnly.Parse(date), 0, 23);

            Assert.Equal(OpenSlotsError.Closed, result.Error);
            Assert.Empty(result.Slots);
            Assert.Equal((name, DateOnly.Parse(nextOpenDay)), result.Holiday);
        }

        /*
         * These tests verify the search for open slots.
         */

        [Fact]
        public async Task OpenSlots_CarryTheServiceThePacificTimeAndALabel()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, Saturday, 14, 15);

            Assert.Null(result.Error);
            Assert.Equal(
                [
                    new OpenSlot(serviceId, "Test Service", new DateTime(2026, 5, 23, 14, 0, 0), "Saturday, 23 May 2026 2:00 PM", false),
                    new OpenSlot(serviceId, "Test Service", new DateTime(2026, 5, 23, 14, 30, 0), "Saturday, 23 May 2026 2:30 PM", false),
                ],
                result.Slots);
            Assert.All(result.Slots, x => Assert.Equal(DateTimeKind.Unspecified, x.Start.Kind));
        }

        // A slot may start on the first hour but not on the last. The day's slots run from 10:00 to 18:30.
        [Theory]
        [InlineData(13, 15, "13:00 13:30 14:00 14:30")]
        [InlineData(0, 11, "10:00 10:30")]
        [InlineData(18, 23, "18:00 18:30")]
        [InlineData(0, 10, "")]
        [InlineData(19, 23, "")]
        public async Task OpenSlots_StartInsideTheHourWindow(int fromHour, int toHour, string expected)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, Monday, fromHour, toHour);

            Assert.Null(result.Error);
            Assert.Equal(expected, string.Join(' ', result.Slots.Select(x => x.Start.ToString("HH:mm"))));
        }

        [Fact]
        public async Task OpenSlots_StopAtTheMaximumWhichIsFiveByDefault()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var byDefault = await this.Service.FindOpenSlotsAsync(serviceId, Monday, 0, 23);
            var two = await this.Service.FindOpenSlotsAsync(serviceId, Monday, 0, 23, maxResults: 2);

            Assert.Equal(5, byDefault.Slots.Count);
            Assert.Equal(byDefault.Slots.Take(2), two.Slots);
            Assert.Equal(10, two.Slots[0].Start.Hour);
        }

        [Fact]
        public async Task OpenSlots_LeaveOutBookedTimes()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 10), serviceId);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, Monday, 10, 12);

            Assert.Equal([11, 11], result.Slots.Select(x => x.Start.Hour));
        }

        // With the 30 extra minutes, a 30-minute service must start by 18:00 to finish by closing
        // at 19:00, and by 16:00 to leave the buffer before a 17:30 booking.
        [Theory]
        [InlineData(null, "16:00 16:30 18:30")]
        [InlineData(false, "16:00 16:30 18:30")]
        [InlineData(true, "16:00")]
        public async Task OpenSlots_LeaveRoomForNailArtOnlyWhenAsked(bool? hasNailArt, string expected)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 17, 30), serviceId);

            var result = hasNailArt == null
                ? await this.Service.FindOpenSlotsAsync(serviceId, Monday, 16, 23)
                : await this.Service.FindOpenSlotsAsync(serviceId, Monday, 16, 23, hasNailArt: hasNailArt.Value);

            Assert.Null(result.Error);
            Assert.All(result.Slots, x => Assert.Equal(hasNailArt ?? false, x.HasNailArt));
            Assert.Equal(expected, string.Join(' ', result.Slots.Select(x => x.Start.ToString("HH:mm"))));
        }

        [Fact]
        public async Task OpenSlots_OnAFullDayAreEmptyWithoutAnError()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 540);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 10), serviceId);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, Monday, 0, 23);

            Assert.Null(result.Error);
            Assert.Empty(result.Slots);
        }

        // At 5:15 PM Pacific it is already tomorrow in UTC, but today can still be searched.
        [Fact]
        public async Task OpenSlots_UseThePacificClockForToday()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            var service = ActivatorUtilities.CreateInstance<AvailabilityService>(
                this.ServiceProvider,
                new FakeClock(CreateDateTime(Today, 17, 15)));

            var today = await service.FindOpenSlotsAsync(serviceId, Today, 0, 23);
            var yesterday = await service.FindOpenSlotsAsync(serviceId, Today.AddDays(-1), 0, 23);

            Assert.Equal(new DateTime(2026, 5, 22, 17, 30, 0), today.Slots[0].Start);
            Assert.Equal(OpenSlotsError.DateInPast, yesterday.Error);
        }

        [Theory]
        [InlineData(-1, 12)]
        [InlineData(10, 24)]
        [InlineData(12, 12)]
        [InlineData(15, 12)]
        public async Task OpenSlots_RejectBadHours(int fromHour, int toHour)
            => await this.AssertErrorAsync(OpenSlotsError.InvalidHours, Monday, fromHour, toHour);

        [Fact]
        public async Task OpenSlots_RejectAPastDate()
            => await this.AssertErrorAsync(OpenSlotsError.DateInPast, Today.AddDays(-1));

        [Fact]
        public async Task OpenSlots_RejectADateMoreThanSixtyDaysAhead()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var lastDay = await this.Service.FindOpenSlotsAsync(serviceId, Today.AddDays(60), 0, 23);

            Assert.Null(lastDay.Error);
            Assert.NotEmpty(lastDay.Slots);
            await this.AssertErrorAsync(OpenSlotsError.DateTooFarAhead, Today.AddDays(61));
        }

        [Fact]
        public async Task OpenSlots_RejectASunday()
            => await this.AssertErrorAsync(OpenSlotsError.Closed, Saturday.AddDays(1));

        [Fact]
        public async Task OpenSlots_RejectAnUnknownService()
        {
            var result = await this.Service.FindOpenSlotsAsync(9999, Monday, 0, 23);

            Assert.Equal(OpenSlotsError.UnknownService, result.Error);
            Assert.Empty(result.Slots);
        }

        [Fact]
        public async Task OpenSlots_RejectAServiceThatIsSwitchedOff()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            (await this.DbContext.Services.SingleAsync(x => x.Id == serviceId)).IsAvailable = false;
            await this.DbContext.SaveChangesAsync();

            var result = await this.Service.FindOpenSlotsAsync(serviceId, Monday, 0, 23);

            Assert.Equal(OpenSlotsError.UnknownService, result.Error);
        }

        [Fact]
        public async Task OpenSlots_NeedAMaximumOfAtLeastOne()
            => await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
                () => this.Service.FindOpenSlotsAsync(1, Monday, 0, 23, maxResults: 0));

        // The service takes 30 minutes, or 60 with nail art. The booking is at 14:00.
        [Theory]
        [InlineData(14, 0, false, true)]
        [InlineData(13, 0, true, true)] // only with nail art
        [InlineData(13, 0, false, false)]
        [InlineData(16, 0, false, false)] // free
        [InlineData(14, 10, false, false)] // not a start time
        [InlineData(20, 0, false, false)] // closed
        public async Task TakenTime_IsOneThatOnlyABookingIsInTheWayOf(int hour, int minute, bool hasNailArt, bool expected)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            await this.SeedAppointmentAsync(CreateDateTime(Monday, 14), serviceId);

            Assert.Equal(expected, await this.Service.IsTimeTakenAsync(CreateDateTime(Monday, hour, minute), serviceId, hasNailArt));
            Assert.False(await this.Service.IsTimeTakenAsync(CreateDateTime(Monday, hour, minute), 9999, hasNailArt));
        }

        [Fact]
        public async Task TakenTime_IsNotInThePast()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);
            var yesterday = CreateDateTime(Today.AddDays(-1), 14);
            await this.SeedAppointmentAsync(yesterday, serviceId);

            Assert.False(await this.Service.IsTimeTakenAsync(yesterday, serviceId, false));
        }

        [Fact]
        public async Task AvailableSlots_CanBeOnTheLastDateThereIs()
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            Assert.NotEmpty(await this.Service.GetAvailableSlotsAsync(DateOnly.MaxValue, serviceId));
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

        private async Task AssertErrorAsync(OpenSlotsError expected, DateOnly date, int fromHour = 0, int toHour = 23)
        {
            var serviceId = await this.SeedServiceAsync(durationMinutes: 30);

            var result = await this.Service.FindOpenSlotsAsync(serviceId, date, fromHour, toHour);

            Assert.Equal(expected, result.Error);
            Assert.Empty(result.Slots);
        }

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
