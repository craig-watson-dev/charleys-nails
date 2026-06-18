namespace CharleysNails.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Web.ViewModels.Administration;
    using CharleysNails.Web.ViewModels.Appointments;

    /// <summary>
    /// Defines operations for managing appointments including creation, retrieval, confirmation, and rating.
    /// </summary>
    public interface IAppointmentsService
    {
        /// <summary>
        /// Returns a single appointment projected as <see cref="AppointmentViewModel"/>.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <returns>The projected appointment, or null if not found.</returns>
        Task<AppointmentViewModel> GetByIdAsync(string id);

        /// <summary>
        /// Returns true if the appointment with <paramref name="id"/> is owned by <paramref name="userId"/>.
        /// Uses a single scalar query; does not fetch the full entity.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <param name="userId">The id of the user to check ownership against.</param>
        Task<bool> IsOwnedByAsync(string id, string userId);

        /// <summary>
        /// Returns a single appointment projected as <see cref="AppointmentRatingViewModel"/>.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        /// <returns>The projected appointment, or null if not found.</returns>
        Task<AppointmentRatingViewModel> GetByIdAsRatingAsync(string id);

        /// <summary>
        /// Returns all appointments ordered by most recent date.
        /// </summary>
        /// <returns>A collection of projected appointments.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetAllAsync();

        /// <summary>
        /// Returns all appointments for a specific salon ordered by most recent date.
        /// </summary>
        /// <param name="salonId">The salon id to filter by.</param>
        /// <returns>A collection of projected appointments for that salon.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetAllBySalonAsync(string salonId);

        /// <summary>
        /// Returns upcoming confirmed appointments for a user, ordered by soonest first.
        /// </summary>
        /// <param name="userId">The user id to filter by.</param>
        /// <returns>A collection of future projected appointments.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetUpcomingByUserAsync(string userId);

        /// <summary>
        /// Returns past confirmed appointments for a user, ordered by soonest first.
        /// </summary>
        /// <param name="userId">The user id to filter by.</param>
        /// <returns>A collection of past projected appointments.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetPastByUserAsync(string userId);

        /// <summary>
        /// Returns all appointments for a given calendar date, ordered by start time ascending.
        /// </summary>
        /// <param name="date">The local date to query.</param>
        /// <returns>A collection of projected appointments that start on <paramref name="date"/>.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetForDateAsync(DateOnly date);

        /// <summary>
        /// Creates and persists a new appointment with a generated GUID id.
        /// </summary>
        /// <param name="userId">The id of the user booking the appointment.</param>
        /// <param name="salonId">The id of the salon.</param>
        /// <param name="serviceId">The id of the nail service.</param>
        /// <param name="dateTime">The scheduled date and time.</param>
        /// <param name="hasNailArt">Whether the nail art add-on (+30 min) was requested.</param>
        /// <returns>The id of the newly created appointment.</returns>
        Task<string> AddAsync(string userId, string salonId, int serviceId, DateTimeOffset dateTime, bool hasNailArt = false);

        /// <summary>
        /// Soft-deletes the appointment with the given id.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        Task DeleteAsync(string id);

        /// <summary>
        /// Marks the appointment as confirmed.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        Task ConfirmAsync(string id);

        /// <summary>
        /// Marks the appointment as declined (sets Confirmed to false).
        /// </summary>
        /// <param name="id">The appointment id.</param>
        Task DeclineAsync(string id);

        /// <summary>
        /// Marks the salon as rated by the user for the given appointment.
        /// </summary>
        /// <param name="id">The appointment id.</param>
        Task RateAppointmentAsync(string id);

        /// <summary>
        /// Returns aggregated data for the admin dashboard: bookings and revenue
        /// per month for the last 12 months, service breakdown for the current month,
        /// and a count of pending (unconfirmed) future appointments.
        /// </summary>
        Task<DashboardViewModel> GetDashboardDataAsync();
    }
}
