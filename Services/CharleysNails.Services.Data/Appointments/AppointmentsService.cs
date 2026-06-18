namespace CharleysNails.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for appointments.
    /// </summary>
    public class AppointmentsService : IAppointmentsService
    {
        private readonly IDeletableEntityRepository<Appointment> appointmentsRepository;
        private readonly IDeletableEntityRepository<SalonService> salonServicesRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="AppointmentsService"/>.
        /// </summary>
        /// <param name="appointmentsRepository">The repository used to access appointment data.</param>
        /// <param name="salonServicesRepository">The repository used to access salon-service data.</param>
        public AppointmentsService(
            IDeletableEntityRepository<Appointment> appointmentsRepository,
            IDeletableEntityRepository<SalonService> salonServicesRepository)
        {
            this.appointmentsRepository = appointmentsRepository;
            this.salonServicesRepository = salonServicesRepository;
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
                    .Where(x => x.SalonService.SalonId == salonId)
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
            var salonServiceId = await this.salonServicesRepository.AllAsNoTracking()
                .Where(x => x.SalonId == salonId && x.ServiceId == serviceId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (salonServiceId == 0)
            {
                throw new InvalidOperationException(
                    $"SalonService was not found for salon '{salonId}' and service '{serviceId}'.");
            }

            var id = Guid.NewGuid().ToString();
            await this.appointmentsRepository.AddAsync(new Appointment
            {
                Id = id,
                DateTime = dateTime,
                UserId = userId,
                SalonServiceId = salonServiceId,
                Confirmed = null,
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
        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var now = DateTime.UtcNow;
            var currentMonthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
            var rangeStart = currentMonthStart.AddMonths(-11);
            var nextMonthStart = currentMonthStart.AddMonths(1);
            var nowOffset = new DateTimeOffset(now, TimeSpan.Zero);

            var confirmed = await this.appointmentsRepository.AllAsNoTracking()
                .Where(x => x.DateTime >= rangeStart && x.DateTime < nextMonthStart && x.Confirmed == true)
                .Select(x => new { x.DateTime, Price = x.SalonService.Price })
                .ToListAsync();

            var currentMonthServiceNames = await this.appointmentsRepository.AllAsNoTracking()
                .Where(x => x.DateTime >= currentMonthStart && x.DateTime < nextMonthStart)
                .Select(x => x.SalonService.Service.Name)
                .ToListAsync();

            var pendingCount = await this.appointmentsRepository.AllAsNoTracking()
                .CountAsync(x => x.Confirmed == null && x.DateTime > nowOffset);

            var monthLabels = new List<string>();
            var appointmentsByMonth = new List<int>();
            var revenueByMonth = new List<decimal>();

            for (int i = -11; i <= 0; i++)
            {
                var monthStart = currentMonthStart.AddMonths(i);
                var monthEnd = monthStart.AddMonths(1);
                monthLabels.Add(monthStart.ToString("MMM yyyy", CultureInfo.InvariantCulture));
                appointmentsByMonth.Add(confirmed.Count(a => a.DateTime >= monthStart && a.DateTime < monthEnd));
                revenueByMonth.Add(confirmed
                    .Where(a => a.DateTime >= monthStart && a.DateTime < monthEnd)
                    .Sum(a => a.Price));
            }

            var serviceGroups = currentMonthServiceNames
                .GroupBy(name => name)
                .OrderBy(g => g.Key)
                .ToList();

            return new DashboardViewModel
            {
                MonthLabels = monthLabels,
                AppointmentsByMonth = appointmentsByMonth,
                RevenueByMonth = revenueByMonth,
                ServiceLabels = serviceGroups.Select(g => g.Key).ToList(),
                ServiceCountsByMonth = serviceGroups.Select(g => g.Count()).ToList(),
                PendingAppointmentsCount = pendingCount,
            };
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
