namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Data.Common;
    using BeautyBooking.Data.Models.Common;

    /// <summary>
    /// Represents a nail service which can be offered by salons.
    /// </summary>
    public class Service : BaseDeletableModel<int>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Service"/> with empty navigation collections.
        /// </summary>
        public Service()
        {
            this.Salons = new HashSet<SalonService>();
        }

        /// <summary>Gets or sets the service name (max 40 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the description of this service (max 700 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.DescriptionMaxLength)]
        public string Description { get; set; } = string.Empty;

        /// <summary>Gets or sets the URL of the service's image.</summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets the duration of this service in minutes.</summary>
        public int DurationMinutes { get; set; }

        /// <summary>Gets or sets the salons that offer this service.</summary>
        public virtual ICollection<SalonService> Salons { get; set; }
    }
}
