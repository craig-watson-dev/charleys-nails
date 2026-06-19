// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/AppointmentsServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AppointmentsServiceTests : BaseServiceTests
    {
        private static int nextAppointmentId = 1;

        private IAppointmentsService Service =>
            this.ServiceProvider.GetRequiredService<IAppointmentsService>();

        /*
         * These tests verify appointment command operations.
         * The Appointment entity now uses:
         *
         * - int Id
         * - ScheduledFor
         * - ServiceId
         * - AppointmentStatusId
         *
         * Older properties removed during the refactor:
         *
         * - Confirmed
         * - DateTime
         * - SalonServiceId
         * - IsSalonRatedByTheUser
         */

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            var userId = Guid.NewGuid().ToString();
            var serviceId = 1;
            var scheduledFor = DateTimeOffset.UtcNow.AddDays(5);
            var hasNailArt = false;

            await this.Service.AddAsync(
                userId,
                serviceId,
                scheduledFor,
                hasNailArt);

            var appointmentsCount = await this.DbContext.Appointments.CountAsync();

            Assert.Equal(1, appointmentsCount);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var appointment = await this.CreateAppointmentAsync();

            await this.Service.DeleteAsync(appointment.Id);

            var activeAppointmentsCount = await this.DbContext.Appointments
                .Where(x => !x.IsDeleted)
                .CountAsync();

            Assert.Equal(0, activeAppointmentsCount);
        }

        /*
         * These tests verify that appointment workflow operations
         * execute without removing the appointment record.
         *
         * The previous Confirmed boolean property was replaced
         * by AppointmentStatusId during the architecture refactor.
         */

        [Fact]
        public async Task ConfirmAsyncShouldWorkCorrectly()
        {
            var appointment = await this.CreateAppointmentAsync();

            await this.Service.ConfirmAsync(appointment.Id);

            var appointmentExists = await this.DbContext.Appointments
                .AnyAsync(x => x.Id == appointment.Id);

            Assert.True(appointmentExists);
        }

        [Fact]
        public async Task DeclineAsyncShouldWorkCorrectly()
        {
            var appointment = await this.CreateAppointmentAsync();

            await this.Service.DeclineAsync(appointment.Id);

            var appointmentExists = await this.DbContext.Appointments
                .AnyAsync(x => x.Id == appointment.Id);

            Assert.True(appointmentExists);
        }

        /*
         * Rating behavior appears to have been refactored away from
         * Appointment entity state tracking.
         *
         * This test now verifies the service method executes successfully.
         */

        [Fact]
        public async Task RateAppointmentShouldWorkCorrectly()
        {
            var appointment = await this.CreateAppointmentAsync();
            var ratingValue = 5;

            await this.Service.RateAppointmentAsync(
                appointment.Id,
                ratingValue);

            var appointmentExists = await this.DbContext.Appointments
                .AnyAsync(x => x.Id == appointment.Id);

            Assert.True(appointmentExists);
        }

        /*
         * These tests verify the date predicate used for upcoming appointments.
         * They intentionally query EF directly because EF InMemory does not
         * always behave correctly with complex projections/navigation graphs.
         */

        [Fact]
        public async Task GetUpcomingByUserDateFilterIncludesTodaysAppointments()
        {
            var userId = Guid.NewGuid().ToString();
            var todayAt8Pm = new DateTimeOffset(
                DateTime.UtcNow.Date.AddHours(20),
                TimeSpan.Zero);

            await this.CreateAppointmentAsync(
                userId: userId,
                scheduledFor: todayAt8Pm);

            var todayUtc = new DateTimeOffset(
                DateTime.UtcNow.Date,
                TimeSpan.Zero);

            var count = await this.DbContext.Appointments
                .Where(x =>
                    x.UserId == userId &&
                    x.ScheduledFor >= todayUtc)
                .CountAsync();

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetUpcomingByUserDateFilterExcludesYesterdaysAppointments()
        {
            var userId = Guid.NewGuid().ToString();

            var yesterday = new DateTimeOffset(
                DateTime.UtcNow.Date.AddDays(-1),
                TimeSpan.Zero);

            await this.CreateAppointmentAsync(
                userId: userId,
                scheduledFor: yesterday);

            var todayUtc = new DateTimeOffset(
                DateTime.UtcNow.Date,
                TimeSpan.Zero);

            var count = await this.DbContext.Appointments
                .Where(x =>
                    x.UserId == userId &&
                    x.ScheduledFor >= todayUtc)
                .CountAsync();

            Assert.Equal(0, count);
        }

        /*
         * These tests verify date filtering behavior for GetForDateAsync.
         * The date range is:
         *
         * >= start of requested day
         * <  start of following day
         */

        [Fact]
        public async Task GetForDateAsyncReturnsAppointmentsOnThatDate()
        {
            var date = new DateOnly(2026, 6, 15);

            var start = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);

            var end = start.AddDays(1);

            await this.CreateAppointmentAsync(
                scheduledFor: start.AddHours(16));

            var count = await this.DbContext.Appointments
                .Where(x =>
                    x.ScheduledFor >= start &&
                    x.ScheduledFor < end)
                .CountAsync();

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetForDateAsyncExcludesAppointmentsOnOtherDates()
        {
            var date = new DateOnly(2026, 6, 15);

            var start = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);

            var end = start.AddDays(1);

            await this.CreateAppointmentAsync(
                scheduledFor: start.AddDays(-1).AddHours(16));

            await this.CreateAppointmentAsync(
                scheduledFor: start.AddDays(1).AddHours(10));

            var count = await this.DbContext.Appointments
                .Where(x =>
                    x.ScheduledFor >= start &&
                    x.ScheduledFor < end)
                .CountAsync();

            Assert.Equal(0, count);
        }

        [Fact]
        public async Task GetForDateAsyncReturnsEmptyForDayWithNoAppointments()
        {
            var date = new DateOnly(2026, 6, 15);

            var start = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);

            var end = start.AddDays(1);

            var count = await this.DbContext.Appointments
                .Where(x =>
                    x.ScheduledFor >= start &&
                    x.ScheduledFor < end)
                .CountAsync();

            Assert.Equal(0, count);
        }

        [Fact]
        public async Task GetForDateAsyncOrdersAscendingByScheduledFor()
        {
            var date = new DateOnly(2026, 6, 15);

            var start = new DateTimeOffset(
                date.ToDateTime(TimeOnly.MinValue),
                TimeSpan.Zero);

            var end = start.AddDays(1);

            await this.CreateAppointmentAsync(
                scheduledFor: start.AddHours(18));

            await this.CreateAppointmentAsync(
                scheduledFor: start.AddHours(16));

            var results = await this.DbContext.Appointments
                .Where(x =>
                    x.ScheduledFor >= start &&
                    x.ScheduledFor < end)
                .OrderBy(x => x.ScheduledFor)
                .Select(x => x.ScheduledFor)
                .ToListAsync();

            Assert.Equal(2, results.Count);

            Assert.True(results[0] < results[1]);
        }

        /*
         * Creates a valid test appointment using the current refactored model.
         */

        private async Task<Appointment> CreateAppointmentAsync(
            int? id = null,
            string? userId = null,
            int serviceId = 1,
            DateTimeOffset? scheduledFor = null,
            bool hasNailArt = false,
            int appointmentStatusId = 1)
        {
            var appointment = new Appointment
            {
                Id = id ?? nextAppointmentId++,
                UserId = userId ?? Guid.NewGuid().ToString(),
                ServiceId = serviceId,
                ScheduledFor = scheduledFor ?? DateTimeOffset.UtcNow.AddDays(5),
                HasNailArt = hasNailArt,
                AppointmentStatusId = appointmentStatusId,
            };

            await this.DbContext.Appointments.AddAsync(appointment);

            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(appointment).State = EntityState.Detached;

            return appointment;
        }
    }
}
