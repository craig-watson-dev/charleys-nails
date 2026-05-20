namespace BeautyBooking.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Represents a booking appointment made by a user at a salon for a specific service.
    /// </summary>
    public class Appointment : BaseDeletableModel<string>
    {
        /// <summary>Gets or sets the scheduled date and time of the appointment.</summary>
        public DateTimeOffset DateTime { get; set; }

        /// <summary>Gets or sets the id of the user who booked the appointment.</summary>
        [Required]
        public string UserId { get; set; }

        /// <summary>Gets or sets the user who booked the appointment.</summary>
        public virtual ApplicationUser User { get; set; }

        /// <summary>Gets or sets the id of the salon where the appointment is booked.</summary>
        [Required]
        public string SalonId { get; set; }

        /// <summary>Gets or sets the salon where the appointment is booked.</summary>
        public virtual Salon Salon { get; set; }

        /// <summary>Gets or sets the id of the service requested.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the service requested at this appointment.</summary>
        public virtual Service Service { get; set; }

        /// <summary>Gets or sets the salon-service join record for this appointment.</summary>
        public virtual SalonService SalonService { get; set; }

        /// <summary>Gets or sets whether the salon has confirmed or declined the appointment, or null if pending.</summary>
        public bool? Confirmed { get; set; }

        /// <summary>Gets or sets whether nail art was added to this appointment (+30 min to service duration).</summary>
        public bool HasNailArt { get; set; }

        /// <summary>Gets or sets whether the user has already submitted a rating for this appointment's salon.</summary>
        public bool? IsSalonRatedByTheUser { get; set; }
    }
}
