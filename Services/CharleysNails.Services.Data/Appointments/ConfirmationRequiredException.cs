// Services/CharleysNails.Services.Data/Appointments/ConfirmationRequiredException.cs
namespace CharleysNails.Services.Data.Appointments
{
    using System;

    /// <summary>
    /// Thrown when a change to an appointment that has ended was not confirmed. It would be final,
    /// because a past appointment is locked once it has been changed.
    /// </summary>
    public class ConfirmationRequiredException : InvalidOperationException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfirmationRequiredException"/> class.
        /// </summary>
        /// <param name="appointmentId">The id of the appointment that was not changed.</param>
        public ConfirmationRequiredException(int appointmentId)
            : base($"Appointment '{appointmentId}' has ended, so changing its status must be confirmed.")
        {
        }
    }
}
