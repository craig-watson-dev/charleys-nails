// Services/CharleysNails.Services.Data/Appointments/AppointmentStatusRules.cs

namespace CharleysNails.Services.Data.Appointments
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using CharleysNails.Data.Common;

    /// <summary>
    /// Pure domain rules governing how an appointment's status may change based solely on
    /// where the appointment sits in time. The current status does NOT constrain the change;
    /// only the time state does. This is the single source of truth used both by the service
    /// (to enforce status changes) and by the details view model (to present valid options).
    /// </summary>
    public static class AppointmentStatusRules
    {
        /// <summary>
        /// Determines the time state of an appointment relative to the supplied current time.
        /// </summary>
        /// <param name="scheduledFor">
        /// The appointment start time, in the application's fake-UTC convention.
        /// </param>
        /// <param name="durationMinutes">
        /// The appointment duration in minutes, used to compute the end time.
        /// </param>
        /// <param name="now">
        /// The current time, in the same fake-UTC convention as <paramref name="scheduledFor"/>.
        /// </param>
        /// <returns>
        /// <see cref="AppointmentTimeState.Future"/> if it has not started,
        /// <see cref="AppointmentTimeState.InProgress"/> if it has started but not ended,
        /// or <see cref="AppointmentTimeState.Past"/> if it has ended.
        /// </returns>
        public static AppointmentTimeState GetTimeState(
            DateTimeOffset scheduledFor,
            int durationMinutes,
            DateTimeOffset now)
        {
            if (now < scheduledFor)
            {
                return AppointmentTimeState.Future;
            }

            if (now < scheduledFor.AddMinutes(durationMinutes))
            {
                return AppointmentTimeState.InProgress;
            }

            return AppointmentTimeState.Past;
        }

        /// <summary>
        /// Gets the set of status names an appointment may be changed to, given its time state.
        /// Future appointments may be confirmed, declined, or cancelled; in-progress appointments
        /// may be completed or cancelled; past appointments are locked (empty).
        /// </summary>
        /// <param name="timeState">
        /// The appointment's current time state.
        /// </param>
        /// <returns>The valid target status names for that time state.</returns>
        public static IReadOnlyList<string> GetValidTransitions(AppointmentTimeState timeState)
            => timeState switch
            {
                AppointmentTimeState.Future => new[]
                {
                    GlobalConstants.AppointmentStatuses.Confirmed,
                    GlobalConstants.AppointmentStatuses.Declined,
                    GlobalConstants.AppointmentStatuses.Cancelled,
                },
                AppointmentTimeState.InProgress => new[]
                {
                    GlobalConstants.AppointmentStatuses.Completed,
                    GlobalConstants.AppointmentStatuses.Cancelled,
                },
                _ => Array.Empty<string>(),
            };

        /// <summary>
        /// Determines whether an appointment in the given time state may be changed to the
        /// given status. Enforcement is time-based only; the current status is irrelevant.
        /// </summary>
        /// <param name="timeState">
        /// The appointment's current time state.
        /// </param>
        /// <param name="targetStatusName">
        /// The status the appointment would be changed to.
        /// </param>
        /// <returns>True if the transition is allowed; otherwise false.</returns>
        public static bool IsValidTransition(AppointmentTimeState timeState, string targetStatusName)
            => GetValidTransitions(timeState).Contains(targetStatusName);
    }
}
