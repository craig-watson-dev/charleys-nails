// CharleysNails.Data.Models.Appointment //
namespace CharleysNails.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a booking appointment made by a user at a salon for a specific service.
    /// </summary>
    public class Appointment : BaseDeletableModel<string>
    {
        /// <summary>Gets or sets the scheduled date and time of the appointment.</summary>
        public DateTimeOffset DateTime { get; set; }

        /// <summary>Gets or sets the id of the user who booked the appointment.</summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>Gets or sets the user who booked the appointment.</summary>
        public virtual ApplicationUser User { get; set; } = null!;

        /// <summary>Gets or sets the id of the salon service requested.</summary>
        public int SalonServiceId { get; set; }

        /// <summary>Gets or sets the salon-service for this appointment.</summary>
        public virtual SalonService SalonService { get; set; } = null!;

        /// <summary>Gets or sets whether the salon has confirmed or declined the appointment, or null if pending.</summary>
        public bool? Confirmed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether nail art was added to this appointment.
        /// Nail art adds extra time to the appointment duration.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>Gets or sets whether the user has already submitted a rating for this appointment's salon.</summary>
        public bool? IsSalonRatedByTheUser { get; set; }
    }
}
