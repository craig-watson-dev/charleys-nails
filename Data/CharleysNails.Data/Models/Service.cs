// Data/CharleysNails.Data/Models/Service.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a service offered by the salon.
    /// </summary>
    public class Service : BaseModel<int>, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets the service name.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service description.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.DescriptionMaxLength)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service duration in minutes.
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the cached average rating for this service.
        /// </summary>
        public decimal AverageRating { get; set; }

        /// <summary>
        /// Gets or sets the total number of reviews submitted for this service.
        /// </summary>
        public int ReviewCount { get; set; }

        /// <summary>
        /// Gets or sets the service image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the service has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the service was soft-deleted,
        /// or null if the service has not been deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the appointments associated with this service.
        /// </summary>
        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
