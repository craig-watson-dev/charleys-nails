namespace BeautyBooking.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines operations for managing appointments including creation, retrieval, confirmation, and rating.
    /// </summary>
    public interface IAppointmentsService
    {
        /// <summary>
        /// Returns a single appointment projected into the specified type.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="id">The appointment id.</param>
        /// <returns>The projected appointment, or null if not found.</returns>
        Task<T> GetByIdAsync<T>(string id);

        /// <summary>
        /// Returns all appointments ordered by most recent date.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <returns>A collection of projected appointments.</returns>
        Task<IEnumerable<T>> GetAllAsync<T>();

        /// <summary>
        /// Returns all appointments for a specific salon ordered by most recent date.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="salonId">The salon id to filter by.</param>
        /// <returns>A collection of projected appointments for that salon.</returns>
        Task<IEnumerable<T>> GetAllBySalonAsync<T>(string salonId);

        /// <summary>
        /// Returns upcoming confirmed appointments for a user, ordered by soonest first.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="userId">The user id to filter by.</param>
        /// <returns>A collection of future projected appointments.</returns>
        Task<IEnumerable<T>> GetUpcomingByUserAsync<T>(string userId);

        /// <summary>
        /// Returns past confirmed appointments for a user, ordered by soonest first.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="userId">The user id to filter by.</param>
        /// <returns>A collection of past projected appointments.</returns>
        Task<IEnumerable<T>> GetPastByUserAsync<T>(string userId);

        /// <summary>
        /// Creates and persists a new appointment with a generated GUID id.
        /// </summary>
        /// <param name="userId">The id of the user booking the appointment.</param>
        /// <param name="salonId">The id of the salon.</param>
        /// <param name="serviceId">The id of the nail service.</param>
        /// <param name="dateTime">The scheduled date and time.</param>
        Task AddAsync(string userId, string salonId, int serviceId, DateTime dateTime);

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
    }
}
