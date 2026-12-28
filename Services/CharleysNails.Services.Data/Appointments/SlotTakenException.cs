// Services/CharleysNails.Services.Data/Appointments/SlotTakenException.cs
namespace CharleysNails.Services.Data.Appointments
{
    using System;

    /// <summary>
    /// Thrown when an appointment cannot be confirmed because another booking now holds its time.
    /// </summary>
    public class SlotTakenException : InvalidOperationException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SlotTakenException"/> class.
        /// </summary>
        /// <param name="appointmentId">The id of the appointment that could not be confirmed.</param>
        public SlotTakenException(int appointmentId)
            : base($"Cannot confirm appointment '{appointmentId}': another booking holds its time.")
        {
        }
    }
}
