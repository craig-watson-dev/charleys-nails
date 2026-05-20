namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Represents a nail service (e.g. Gel Polish Manicure) that belongs to a category and can be offered by salons.
    /// </summary>
    public class Service : BaseDeletableModel<int>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Service"/> with empty navigation collections.
        /// </summary>
        public Service()
        {
            this.Salons = new HashSet<SalonService>();
            this.Appointments = new HashSet<Appointment>();
        }

        /// <summary>Gets or sets the service name (max 40 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the id of the category this service belongs to.</summary>
        public int CategoryId { get; set; }

        /// <summary>Gets or sets the category this service belongs to.</summary>
        public virtual Category Category { get; set; }

        /// <summary>Gets or sets the description of this service (max 700 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.DescriptionMaxLength)]
        public string Description { get; set; }

        /// <summary>Gets or sets the URL of the service's image.</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the duration of this service in minutes.</summary>
        public int DurationMinutes { get; set; }

        /// <summary>Gets or sets the salons that offer this service.</summary>
        public virtual ICollection<SalonService> Salons { get; set; }

        /// <summary>Gets or sets the appointments booked for this service.</summary>
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
