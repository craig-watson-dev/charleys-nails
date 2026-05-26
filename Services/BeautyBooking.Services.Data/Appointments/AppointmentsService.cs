namespace BeautyBooking.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Appointments;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for appointments.
    /// </summary>
    public class AppointmentsService : IAppointmentsService
    {
        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="AppointmentsService"/>.
        /// </summary>
        /// <param name="appointmentsRepository">The repository used to access appointment data.</param>
        public AppointmentsService(IDeletableEntityRepository<Appointment> appointmentsRepository)
        {
            this.appointmentsRepository = appointmentsRepository;
        }

        /// <inheritdoc/>
        public async Task<AppointmentViewModel> GetByIdAsync(string id) =>
            await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<bool> IsOwnedByAsync(string id, string userId) =>
            await this.appointmentsRepository.AllAsNoTracking()
                .Where(x => x.Id == id && x.UserId == userId)
                .AnyAsync();

        /// <inheritdoc/>
        public async Task<AppointmentRatingViewModel> GetByIdAsRatingAsync(string id) =>
            await AppointmentMapper.ProjectToRatingViewModels(
                this.appointmentsRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetAllAsync() =>
            await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All()
                    .OrderByDescending(x => x.DateTime)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetAllBySalonAsync(string salonId) =>
            await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All()
                    .Where(x => x.SalonId == salonId)
                    .OrderByDescending(x => x.DateTime)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetUpcomingByUserAsync(string userId)
        {
            var todayUtc = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
            return await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All()
                    .Where(x => x.UserId == userId && x.DateTime >= todayUtc)
                    .OrderBy(x => x.DateTime)).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetPastByUserAsync(string userId)
        {
            var todayUtc = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
            return await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All()
                    .Where(x => x.UserId == userId
                            && x.DateTime < todayUtc
                            && x.Confirmed == true)
                    .OrderBy(x => x.DateTime)).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<AppointmentViewModel>> GetForDateAsync(DateOnly date)
        {
            var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            var end = start.AddDays(1);
            return await AppointmentMapper.ProjectToViewModels(
                this.appointmentsRepository.All()
                    .Where(x => x.DateTime >= start && x.DateTime < end)
                    .OrderBy(x => x.DateTime)).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<string> AddAsync(string userId, string salonId, int serviceId, DateTimeOffset dateTime, bool hasNailArt = false)
        {
            var id = Guid.NewGuid().ToString();
            await this.appointmentsRepository.AddAsync(new Appointment
            {
                Id = id,
                DateTime = dateTime,
                UserId = userId,
                SalonId = salonId,
                ServiceId = serviceId,
                Confirmed = true,
                HasNailArt = hasNailArt,
            });
            await this.appointmentsRepository.SaveChangesAsync();
            return id;
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(string id)
        {
            var appointment =
                await this.appointmentsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (appointment is null)
            {
                throw new InvalidOperationException($"Appointment with id '{id}' was not found.");
            }

            this.appointmentsRepository.Delete(appointment);
            await this.appointmentsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task ConfirmAsync(string id)
        {
            var appointment =
                await this.appointmentsRepository
                .All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (appointment is null)
            {
                throw new InvalidOperationException($"Appointment with id '{id}' was not found.");
            }

            appointment.Confirmed = true;
            await this.appointmentsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeclineAsync(string id)
        {
            var appointment =
                await this.appointmentsRepository
                .All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (appointment is null)
            {
                throw new InvalidOperationException($"Appointment with id '{id}' was not found.");
            }

            appointment.Confirmed = false;
            await this.appointmentsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task RateAppointmentAsync(string id)
        {
            var appointment =
                await this.appointmentsRepository
                .All()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (appointment is null)
            {
                throw new InvalidOperationException($"Appointment with id '{id}' was not found.");
            }

            appointment.IsSalonRatedByTheUser = true;
            await this.appointmentsRepository.SaveChangesAsync();
        }
    }
}