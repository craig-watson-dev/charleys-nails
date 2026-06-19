// Data/CharleysNails.Data/Models/Appointment.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a booking appointment made by a user for a specific service.
    /// </summary>
    public class Appointment : BaseModel<int>, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets the scheduled appointment date and time.
        /// </summary>
        public DateTimeOffset ScheduledFor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether nail art was added to the appointment.
        /// Nail art adds additional time to the service duration.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the appointment has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the appointment was soft-deleted,
        /// or null if the appointment has not been deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the id of the user who booked the appointment.
        /// </summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the id of the service requested for the appointment.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the appointment workflow status id.
        /// </summary>
        public int AppointmentStatusId { get; set; }

        /// <summary>
        /// Gets or sets the user who booked the appointment.
        /// </summary>
        public virtual ApplicationUser User { get; set; } = null!;

        /// <summary>
        /// Gets or sets the service requested for the appointment.
        /// </summary>
        public virtual Service Service { get; set; } = null!;

        /// <summary>
        /// Gets or sets the workflow status for the appointment.
        /// </summary>
        public virtual AppointmentStatus AppointmentStatus { get; set; } = null!;
    }
}
