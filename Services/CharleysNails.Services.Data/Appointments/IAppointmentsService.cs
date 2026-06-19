// Services/CharleysNails.Services.Data/Appointments/IAppointmentsService.cs
namespace CharleysNails.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Appointments;

    /// <summary>
    /// Defines appointment data operations used by the application.
    /// </summary>
    public interface IAppointmentsService
    {
        Task<int> AddAsync(
            string userId,
            int serviceId,
            DateTimeOffset scheduledFor,
            bool hasNailArt = false);

        Task ConfirmAsync(int id);

        Task DeclineAsync(int id);

        Task DeleteAsync(int id);

        Task<IEnumerable<AppointmentViewModel>> GetAllAsync();

        Task<AppointmentViewModel?> GetByIdAsync(int id);

        Task<AppointmentRatingViewModel?> GetByIdAsRatingAsync(int id);

        Task<DashboardViewModel> GetDashboardDataAsync();

        Task<IEnumerable<AppointmentViewModel>> GetForDateAsync(DateOnly date);

        Task<IEnumerable<AppointmentViewModel>> GetPastByUserAsync(string userId);

        Task<IEnumerable<AppointmentViewModel>> GetUpcomingByUserAsync(string userId);

        Task<bool> IsOwnedByAsync(int id, string userId);

        Task RateAppointmentAsync(int id, int rateValue);
    }
}
