// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentViewModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System;

    /// <summary>
    /// View model representing a single appointment for display in the appointments list.
    /// </summary>
    public class AppointmentViewModel
    {
        /// <summary>
        /// Gets or sets the appointment workflow status name.
        /// </summary>
        public string AppointmentStatusName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the nail art add-on was booked.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>
        /// Gets or sets the appointment id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the appointment's start time has passed.
        /// Set from the application clock, because times are stored as Pacific wall-clock time
        /// and must not be compared with the server's or browser's own clock.
        /// </summary>
        public bool IsPast { get; set; }

        /// <summary>
        /// Gets or sets the scheduled date and time of the appointment.
        /// </summary>
        public DateTimeOffset ScheduledFor { get; set; }

        /// <summary>
        /// Gets or sets the base service duration in minutes.
        /// </summary>
        public int ServiceDurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the id of the service booked.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the name of the service booked.
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the user who booked the appointment.
        /// </summary>
        public string UserEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name of the user who booked the appointment.
        /// </summary>
        public string UserFirstName { get; set; } = string.Empty;
    }
}
