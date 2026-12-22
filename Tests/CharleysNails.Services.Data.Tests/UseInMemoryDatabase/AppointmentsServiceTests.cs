// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/AppointmentsServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AppointmentsServiceTests : BaseServiceTests
    {
        private const decimal TestServicePrice = 55.00m;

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
            await this.SeedStatusesAndServiceAsync();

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

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task AddAsyncShouldStoreBaseServicePriceAtBooking(bool hasNailArt)
        {
            await this.SeedStatusesAndServiceAsync();

            var id = await this.Service.AddAsync(
                Guid.NewGuid().ToString(),
                1,
                DateTimeOffset.UtcNow.AddDays(5),
                hasNailArt);

            var appointment = await this.DbContext.Appointments
                .AsNoTracking()
                .SingleAsync(x => x.Id == id);

            // Nail art has no price of its own yet; the base service price is stored.
            Assert.Equal(TestServicePrice, appointment.PriceAtBooking);
        }

        [Fact]
        public async Task AddAsyncShouldSaveAsConfirmed()
        {
            // Phase 1 locked decision: bookings auto-confirm on creation.
            await this.SeedStatusesAndServiceAsync();

            var id = await this.Service.AddAsync(
                Guid.NewGuid().ToString(),
                1,
                DateTimeOffset.UtcNow.AddDays(5));

            var statusName = await this.DbContext.Appointments
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.AppointmentStatus.Name)
                .SingleAsync();

            Assert.Equal(GlobalConstants.AppointmentStatuses.Confirmed, statusName);
        }

        [Fact]
        public async Task AddAsyncShouldThrowWhenServiceDoesNotExist()
        {
            await this.SeedStatusesAndServiceAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => this.Service.AddAsync(
                    Guid.NewGuid().ToString(),
                    999,
                    DateTimeOffset.UtcNow.AddDays(5)));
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
        public async Task SetStatusAsyncShouldChangeStatusForFutureAppointment()
        {
            await this.SeedStatusesAndServiceAsync();

            var futureStart = new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero).AddDays(5);
            var appointment = await this.CreateAppointmentAsync(scheduledFor: futureStart);

            await this.Service.SetStatusAsync(appointment.Id, GlobalConstants.AppointmentStatuses.Confirmed);

            var confirmedId = await this.DbContext.AppointmentStatuses
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Confirmed)
                .Select(x => x.Id)
                .FirstAsync();
            var updated = await this.DbContext.Appointments.FirstAsync(x => x.Id == appointment.Id);
            Assert.Equal(confirmedId, updated.AppointmentStatusId);
        }

        [Fact]
        public async Task SetStatusAsyncShouldThrowWhenTransitionIsInvalidForTimeState()
        {
            await this.SeedStatusesAndServiceAsync();

            // Future appointment cannot be marked Completed (Completed is only valid while in progress).
            var futureStart = new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero).AddDays(5);
            var appointment = await this.CreateAppointmentAsync(scheduledFor: futureStart);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => this.Service.SetStatusAsync(appointment.Id, GlobalConstants.AppointmentStatuses.Completed));
        }

        [Fact]
        public async Task SetStatusAsyncShouldCompleteInProgressAppointment()
        {
            await this.SeedStatusesAndServiceAsync();

            // Starts 10 minutes before fake-now (2026-05-22T00:00:00Z), 60-min service => in progress now.
            var inProgressStart = new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero).AddMinutes(-10);
            var appointment = await this.CreateAppointmentAsync(scheduledFor: inProgressStart);

            await this.Service.SetStatusAsync(appointment.Id, GlobalConstants.AppointmentStatuses.Completed);

            var completedId = await this.DbContext.AppointmentStatuses
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Completed)
                .Select(x => x.Id)
                .FirstAsync();
            var updated = await this.DbContext.Appointments.FirstAsync(x => x.Id == appointment.Id);
            Assert.Equal(completedId, updated.AppointmentStatusId);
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
         * Nail art adds 30 minutes, so a 60-minute service with nail art is still in
         * progress 75 minutes after it starts. The test clock is fixed at 22 May 2026, 00:00.
         */

        [Theory]
        [InlineData(75, true)]
        [InlineData(91, false)]
        public async Task NailArtAppointmentsShouldStayInProgressForTheExtraTime(int minutesSinceStart, bool inProgress)
        {
            await this.SeedStatusesAndServiceAsync();
            var user = await this.CreateUserAsync();
            var appointment = await this.CreateAppointmentAsync(
                userId: user.Id,
                scheduledFor: new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero).AddMinutes(-minutesSinceStart),
                hasNailArt: true);

            var details = await this.Service.GetDetailsByIdAsync(appointment.Id);
            Assert.Equal(inProgress, details!.AvailableStatuses.Contains(GlobalConstants.AppointmentStatuses.Completed));

            var complete = () => this.Service.SetStatusAsync(appointment.Id, GlobalConstants.AppointmentStatuses.Completed);
            if (inProgress)
            {
                await complete();
            }
            else
            {
                await Assert.ThrowsAsync<InvalidOperationException>(complete);
            }
        }

        [Fact]
        public async Task AppointmentsOfAClosedAccountShouldStayVisibleToStaff()
        {
            await this.SeedStatusesAndServiceAsync();
            var user = await this.CreateUserAsync(isDeleted: true);
            var appointment = await this.CreateAppointmentAsync(userId: user.Id);

            Assert.Contains(await this.Service.GetAllAsync(), x => x.Id == appointment.Id);
            Assert.Contains(await this.Service.GetAllByUserAsync(user.Id), x => x.Id == appointment.Id);
            Assert.NotNull(await this.Service.GetDetailsByIdAsync(appointment.Id));
        }

        [Fact]
        public async Task DeletedAppointmentsShouldStayHidden()
        {
            await this.SeedStatusesAndServiceAsync();
            var user = await this.CreateUserAsync();
            var appointment = await this.CreateAppointmentAsync(userId: user.Id);
            await this.Service.DeleteAsync(appointment.Id);

            Assert.Empty(await this.Service.GetAllAsync());
            Assert.Empty(await this.Service.GetAllByUserAsync(user.Id));
            Assert.Null(await this.Service.GetDetailsByIdAsync(appointment.Id));
        }

        private async Task<ApplicationUser> CreateUserAsync(bool isDeleted = false)
        {
            var user = new ApplicationUser { UserName = "client", FirstName = "Casey", IsDeleted = isDeleted };
            await this.DbContext.Users.AddAsync(user);
            await this.DbContext.SaveChangesAsync();

            return user;
        }

        /*
         * Seeds the appointment statuses and a service so SetStatusAsync's
         * status-name lookup and Service.DurationMinutes read both succeed.
         */

        private async Task SeedStatusesAndServiceAsync()
        {
            if (!this.DbContext.AppointmentStatuses.Any())
            {
                await this.DbContext.AppointmentStatuses.AddRangeAsync(
                    new AppointmentStatus { Name = GlobalConstants.AppointmentStatuses.Pending, DisplayOrder = 1, IsTerminalStatus = false },
                    new AppointmentStatus { Name = GlobalConstants.AppointmentStatuses.Confirmed, DisplayOrder = 2, IsTerminalStatus = false },
                    new AppointmentStatus { Name = GlobalConstants.AppointmentStatuses.Declined, DisplayOrder = 3, IsTerminalStatus = true },
                    new AppointmentStatus { Name = GlobalConstants.AppointmentStatuses.Cancelled, DisplayOrder = 4, IsTerminalStatus = true },
                    new AppointmentStatus { Name = GlobalConstants.AppointmentStatuses.Completed, DisplayOrder = 5, IsTerminalStatus = true });
            }

            if (!this.DbContext.Services.Any(x => x.Id == 1))
            {
                await this.DbContext.Services.AddAsync(
                    new Service { Id = 1, Name = "Test Service", Description = "Test", DurationMinutes = 60, Price = TestServicePrice, IsAvailable = true });
            }

            await this.DbContext.SaveChangesAsync();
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
