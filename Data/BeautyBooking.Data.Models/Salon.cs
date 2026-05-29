namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Represents a nail salon that offers services and accepts appointment bookings.
    /// </summary>
    public class Salon : BaseDeletableModel<string>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Salon"/> with empty navigation collections.
        /// </summary>
        public Salon()
        {
            this.Appointments = new HashSet<Appointment>();
            this.Services = new HashSet<SalonService>();
        }

        /// <summary>Gets or sets the salon name (max 40 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the URL of the salon's image.</summary>
        [Required]
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the id of the user who owns this salon, or null if unassigned.</summary>
        public string OwnerId { get; set; }

        /// <summary>Gets or sets the user who owns this salon.</summary>
        public virtual ApplicationUser Owner { get; set; }

        /// <summary>Gets or sets the id of the city where this salon is located.</summary>
        public int CityId { get; set; }

        /// <summary>Gets or sets the city where this salon is located.</summary>
        public virtual City City { get; set; }

        /// <summary>Gets or sets the street address of this salon (max 100 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.AddressMaxLength)]
        public string Address { get; set; }

        /// <summary>Gets or sets the phone number for this salon.</summary>
        [MaxLength(20)]
        public string Phone { get; set; }

        /// <summary>Gets or sets the contact email for this salon.</summary>
        [MaxLength(100)]
        public string ContactEmail { get; set; }

        /// <summary>Gets or sets the cumulative average rating of this salon.</summary>
        public double Rating { get; set; }

        /// <summary>Gets or sets the total number of users who have submitted a rating.</summary>
        public int RatersCount { get; set; }

        /// <summary>Gets or sets the services offered by this salon.</summary>
        public virtual ICollection<SalonService> Services { get; set; }

        /// <summary>Gets or sets the appointments booked at this salon.</summary>
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
