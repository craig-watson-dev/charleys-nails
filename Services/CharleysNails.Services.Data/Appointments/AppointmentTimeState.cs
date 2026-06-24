// Services/CharleysNails.Services.Data/Appointments/AppointmentTimeState.cs

namespace CharleysNails.Services.Data.Appointments
{
    /// <summary>
    /// Represents where an appointment sits in time relative to now,
    /// which governs whether and how its status may be changed.
    /// </summary>
    public enum AppointmentTimeState
    {
        /// <summary>
        /// The appointment is scheduled to start in the future.
        /// </summary>
        Future,

        /// <summary>
        /// The appointment has started but has not yet ended (in progress now).
        /// </summary>
        InProgress,

        /// <summary>
        /// The appointment has already ended.
        /// </summary>
        Past,
    }
}
