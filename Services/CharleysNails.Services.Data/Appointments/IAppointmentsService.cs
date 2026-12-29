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
        /// <summary>
        /// Creates a new appointment in the Confirmed status (Phase 1 auto-confirm),
        /// capturing the service's current price.
        /// </summary>
        /// <param name="userId">The id of the user the appointment belongs to.</param>
        /// <param name="serviceId">The id of the booked service.</param>
        /// <param name="scheduledFor">The date and time the appointment is scheduled for.</param>
        /// <param name="hasNailArt">Whether the appointment includes nail art.</param>
        /// <returns>The id of the newly created appointment.</returns>
        Task<int> AddAsync(string userId, int serviceId, DateTimeOffset scheduledFor, bool hasNailArt = false);

        /// <summary>
        /// Soft-deletes the given appointment.
        /// </summary>
        /// <param name="id">The id of the appointment to delete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task DeleteAsync(int id);

        /// <summary>
        /// Gets all appointments, ordered by most recent first.
        /// </summary>
        /// <returns>A collection of appointment view models.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetAllAsync();

        /// <summary>
        /// Gets all appointment statuses, ordered by display order, for use in filter controls.
        /// </summary>
        /// <returns>A collection of appointment status view models.</returns>
        Task<IEnumerable<AppointmentStatusViewModel>> GetAllStatusesAsync();

        /// <summary>
        /// Gets a single appointment by its id.
        /// </summary>
        /// <param name="id">The id of the appointment.</param>
        /// <returns>The matching appointment view model, or null if not found.</returns>
        Task<AppointmentViewModel?> GetByIdAsync(int id);

        /// <summary>
        /// Gets a single appointment by its id, projected as a rating view model.
        /// </summary>
        /// <param name="id">The id of the appointment.</param>
        /// <returns>The matching rating view model, or null if not found.</returns>
        Task<AppointmentRatingViewModel?> GetByIdAsRatingAsync(int id);

        /// <summary>
        /// Gets the full details for a single appointment, including the status changes
        /// currently permitted by the time-based transition rules.
        /// </summary>
        /// <param name="id">The id of the appointment.</param>
        /// <returns>The matching appointment details view model, or null if not found.</returns>
        Task<AppointmentDetailsViewModel?> GetDetailsByIdAsync(int id);

        /// <summary>
        /// Gets the aggregated data used to populate the staff dashboard.
        /// </summary>
        /// <returns>The dashboard view model.</returns>
        Task<DashboardViewModel> GetDashboardDataAsync();

        /// <summary>
        /// Gets all appointments scheduled on the given date.
        /// </summary>
        /// <param name="date">The date to filter appointments by.</param>
        /// <returns>A collection of appointment view models for that date.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetForDateAsync(DateOnly date);

        /// <summary>
        /// Gets a user's past appointments, ordered by most recent first.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>A collection of the user's past appointment view models.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetPastByUserAsync(string userId);

        /// <summary>
        /// Gets a user's upcoming appointments, ordered by soonest first.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>A collection of the user's upcoming appointment view models.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetUpcomingByUserAsync(string userId);

        /// <summary>
        /// Gets all appointments for the given user (past and upcoming), most recent first.
        /// </summary>
        /// <param name="userId">The id of the user whose appointments to retrieve.</param>
        /// <returns>All of the user's appointments ordered by scheduled time descending.</returns>
        Task<IEnumerable<AppointmentViewModel>> GetAllByUserAsync(string userId);

        /// <summary>
        /// Gets all of a user's appointments with their reviews, newest first, for the
        /// personal data download.
        /// </summary>
        /// <param name="userId">The user's identifier.</param>
        /// <returns>The user's appointments.</returns>
        Task<IReadOnlyList<AppointmentExportViewModel>> GetExportByUserAsync(string userId);

        /// <summary>
        /// Gets the id of the user who booked the given appointment, or null if not found.
        /// </summary>
        /// <param name="appointmentId">The appointment id.</param>
        /// <returns>The booking user's id, or null.</returns>
        Task<string?> GetOwnerUserIdAsync(int appointmentId);

        /// <summary>
        /// Determines whether the given appointment belongs to the given user.
        /// </summary>
        /// <param name="id">The id of the appointment.</param>
        /// <param name="userId">The id of the user.</param>
        /// <returns>True if the appointment belongs to the user; otherwise false.</returns>
        Task<bool> IsOwnedByAsync(int id, string userId);

        /// <summary>
        /// Records or updates (upserts) the rating and optional review for the given appointment.
        /// </summary>
        /// <param name="id">The id of the appointment being rated.</param>
        /// <param name="rateValue">The rating value to record.</param>
        /// <param name="reviewText">The optional written review to record.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RateAppointmentAsync(int id, int rateValue, string? reviewText = null);

        /// <summary>
        /// Changes the given appointment's status to the named status, enforcing the
        /// time-based transition rules. Marking a no-show also removes any review of it. Throws if the transition is not permitted for the
        /// appointment's current time state (e.g. changing a past appointment, or marking a
        /// future appointment Completed). Throws <see cref="SlotTakenException"/> when a declined or
        /// cancelled appointment cannot be confirmed because another booking now holds its time.
        /// Throws <see cref="ConfirmationRequiredException"/> when the appointment has ended and the
        /// change was not confirmed.
        /// </summary>
        /// <param name="id">The id of the appointment to update.</param>
        /// <param name="statusName">The target status name.</param>
        /// <param name="confirmed">Whether staff confirmed a change that cannot be undone.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task SetStatusAsync(int id, string statusName, bool confirmed = false);
    }
}
