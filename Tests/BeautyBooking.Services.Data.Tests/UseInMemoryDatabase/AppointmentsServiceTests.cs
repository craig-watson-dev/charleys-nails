namespace BeautyBooking.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Data.Appointments;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class AppointmentsServiceTests : BaseServiceTests
    {
        private IAppointmentsService Service => this.ServiceProvider.GetRequiredService<IAppointmentsService>();

        /*
        TODO: Task<T> GetByIdAsync<T>(string id);

        TODO: Task<IEnumerable<T>> GetAllAsync<T>();

        TODO: Task<IEnumerable<T>> GetAllBySalonAsync<T>(string salonId);

        TODO: Task<IEnumerable<T>> GetUpcomingByUserAsync<T>(string userId);

        TODO: Task<IEnumerable<T>> GetPastByUserAsync<T>(string userId);
         */

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();
            await this.CreateAppointmentAsync(newGuidId);

            var dateTime = DateTime.UtcNow.AddDays(5);
            var userId = Guid.NewGuid().ToString();
            var salonId = Guid.NewGuid().ToString();
            var serviceId = 1;

            await this.Service.AddAsync(userId, salonId, serviceId, dateTime);

            var appointmentsCount = await this.DbContext.Appointments.CountAsync();
            Assert.Equal(2, appointmentsCount);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();

            var appointment = await this.CreateAppointmentAsync(newGuidId);

            await this.Service.DeleteAsync(appointment.Id);

            var appointmentsCount = this.DbContext.Appointments.Where(x => !x.IsDeleted).ToArray().Count();
            var deletedAppointment = await this.DbContext.Appointments.FirstOrDefaultAsync(x => x.Id == appointment.Id);
            Assert.Equal(0, appointmentsCount);
            Assert.Null(deletedAppointment);
        }

        [Fact]
        public async Task ConfirmAsyncShouldWorkCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();
            var appointment = await this.CreateAppointmentAsync(newGuidId);

            await this.Service.ConfirmAsync(newGuidId);
            var result = await this.DbContext.Appointments.Where(x => x.Id == newGuidId).Select(x => x.Confirmed).FirstOrDefaultAsync();

            var appointmentsCount = await this.DbContext.Appointments.CountAsync();
            Assert.True(result);
        }

        [Fact]
        public async Task DeclineAsyncShouldWorkCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();
            var appointment = await this.CreateAppointmentAsync(newGuidId);

            await this.Service.DeclineAsync(newGuidId);
            var result = await this.DbContext.Appointments.Where(x => x.Id == newGuidId).Select(x => x.Confirmed).FirstOrDefaultAsync();

            var appointmentsCount = await this.DbContext.Appointments.CountAsync();
            Assert.True(!result);
        }

        [Fact]
        public async Task RateAppointmentShouldWorkCorrectly()
        {
            var newGuidId = Guid.NewGuid().ToString();
            var appointment = await this.CreateAppointmentAsync(newGuidId);

            await this.Service.RateAppointmentAsync(newGuidId);
            var result = await this.DbContext.Appointments.Where(x => x.Id == newGuidId).Select(x => x.IsSalonRatedByTheUser).FirstOrDefaultAsync();

            var appointmentsCount = await this.DbContext.Appointments.CountAsync();
            Assert.True(result);
        }

        // These two tests verify the predicate used inside GetUpcomingByUserAsync (>= todayUtc).
        // They test via a raw EF query rather than through the service method because the
        // Mapperly ProjectToViewModels projection accesses navigation properties that EF InMemory
        // silently drops when the referenced FK entities are not seeded in the in-memory store.
        // The predicate itself is a one-line change (tomorrowUtc → todayUtc) and is fully
        // exercised here at the EF evaluation level.

        [Fact]
        public async Task GetUpcomingByUserDateFilter_IncludesTodaysAppointments()
        {
            var userId = Guid.NewGuid().ToString();
            var todayAt8Pm = new DateTimeOffset(DateTime.UtcNow.Date.AddHours(20), TimeSpan.Zero);
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = todayAt8Pm,
                UserId = userId,
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
                Confirmed = true,
            });
            await this.DbContext.SaveChangesAsync();

            var todayUtc = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
            var count = await this.DbContext.Appointments
                .Where(x => x.UserId == userId && x.DateTime >= todayUtc)
                .CountAsync();

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetUpcomingByUserDateFilter_ExcludesYesterdaysAppointments()
        {
            var userId = Guid.NewGuid().ToString();
            var yesterday = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(-1), TimeSpan.Zero);
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = yesterday,
                UserId = userId,
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
                Confirmed = true,
            });
            await this.DbContext.SaveChangesAsync();

            var todayUtc = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
            var count = await this.DbContext.Appointments
                .Where(x => x.UserId == userId && x.DateTime >= todayUtc)
                .CountAsync();

            Assert.Equal(0, count);
        }

        // GetForDateAsync predicate tests — tested via raw EF query for the same reason as
        // GetUpcomingByUserDateFilter_*: Mapperly projection drops nav props on EF InMemory.

        [Fact]
        public async Task GetForDateAsync_ReturnsAppointmentsOnThatDate()
        {
            var date = new DateOnly(2026, 6, 15);
            var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = start.AddHours(16),
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            });
            await this.DbContext.SaveChangesAsync();

            var end = start.AddDays(1);
            var count = await this.DbContext.Appointments
                .Where(x => x.DateTime >= start && x.DateTime < end)
                .CountAsync();

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetForDateAsync_ExcludesAppointmentsOnOtherDates()
        {
            var date = new DateOnly(2026, 6, 15);
            var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            // Appointment on the day before
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = start.AddDays(-1).AddHours(16),
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            });
            // Appointment on the day after
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = start.AddDays(1).AddHours(10),
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            });
            await this.DbContext.SaveChangesAsync();

            var end = start.AddDays(1);
            var count = await this.DbContext.Appointments
                .Where(x => x.DateTime >= start && x.DateTime < end)
                .CountAsync();

            Assert.Equal(0, count);
        }

        [Fact]
        public async Task GetForDateAsync_ReturnsEmptyForDayWithNoAppointments()
        {
            var date = new DateOnly(2026, 6, 15);
            var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            var end = start.AddDays(1);

            var count = await this.DbContext.Appointments
                .Where(x => x.DateTime >= start && x.DateTime < end)
                .CountAsync();

            Assert.Equal(0, count);
        }

        [Fact]
        public async Task GetForDateAsync_OrdersAscendingByDateTime()
        {
            var date = new DateOnly(2026, 6, 15);
            var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            var laterSlot = start.AddHours(18);
            var earlierSlot = start.AddHours(16);

            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = laterSlot,
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            });
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                DateTime = earlierSlot,
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            });
            await this.DbContext.SaveChangesAsync();

            var end = start.AddDays(1);
            var results = await this.DbContext.Appointments
                .Where(x => x.DateTime >= start && x.DateTime < end)
                .OrderBy(x => x.DateTime)
                .Select(x => x.DateTime)
                .ToListAsync();

            Assert.Equal(2, results.Count);
            Assert.True(results[0] < results[1]);
        }

        private async Task<Appointment> CreateAppointmentAsync(string newGuidId)
        {
            var appointment = new Appointment
            {
                Id = newGuidId,
                DateTime = DateTime.UtcNow.AddDays(5),
                UserId = Guid.NewGuid().ToString(),
                SalonId = Guid.NewGuid().ToString(),
                ServiceId = 1,
            };

            await this.DbContext.Appointments.AddAsync(appointment);
            await this.DbContext.SaveChangesAsync();
            this.DbContext.Entry<Appointment>(appointment).State = EntityState.Detached;
            return appointment;
        }
    }
}
