namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Join entity representing the many-to-many relationship between a salon and a service,
    /// tracking availability and price at that specific salon.
    /// </summary>
    public class SalonService : BaseDeletableModel<int>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="SalonService"/> with an empty appointments collection.
        /// </summary>
        public SalonService()
        {
            this.Appointments = new HashSet<Appointment>();
        }

        /// <summary>Gets or sets the id of the salon offering the service.</summary>
        [Required]
        public string SalonId { get; set; } = string.Empty;

        /// <summary>Gets or sets the salon offering the service.</summary>
        public virtual Salon Salon { get; set; } = null!;

        /// <summary>Gets or sets the id of the service being offered.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the service being offered.</summary>
        public virtual Service Service { get; set; } = null!;

        /// <summary>Gets or sets a value indicating whether this service is currently available at this salon.</summary>
        public bool Available { get; set; }

        /// <summary>Gets or sets the price of this service at this salon.</summary>
        public decimal Price { get; set; }

        /// <summary>Gets or sets the appointments booked for this salon-service combination.</summary>
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
