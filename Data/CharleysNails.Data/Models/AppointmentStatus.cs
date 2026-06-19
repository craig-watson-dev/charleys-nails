// Data/CharleysNails.Data/Models/AppointmentStatus.cs
namespace CharleysNails.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;

    /// <summary>
    /// Represents an appointment workflow status such as pending, confirmed, declined, or completed.
    /// </summary>
    public class AppointmentStatus
    {
        /// <summary>
        /// Gets or sets the appointment status id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the appointment status name.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.AppointmentStatusNameMaxLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the appointment status description.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.AppointmentStatusDescriptionMaxLength)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this status represents a terminal appointment state.
        /// </summary>
        public bool IsTerminalStatus { get; set; }

        /// <summary>
        /// Gets or sets the display order used when rendering appointment statuses in the UI.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the appointments assigned to this status.
        /// </summary>
        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
