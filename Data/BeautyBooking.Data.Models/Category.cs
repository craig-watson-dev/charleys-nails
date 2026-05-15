namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Represents a nail service category (e.g. Manicure, Pedicure) that groups related services and salons.
    /// </summary>
    public class Category : BaseDeletableModel<int>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="Category"/> with empty navigation collections.
        /// </summary>
        public Category()
        {
            this.Services = new HashSet<Service>();
            this.Salons = new HashSet<Salon>();
        }

        /// <summary>Gets or sets the category name (max 40 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the category description (max 700 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.DescriptionMaxLength)]
        public string Description { get; set; }

        /// <summary>Gets or sets the URL of the category's hero image.</summary>
        [Required]
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the services that belong to this category.</summary>
        public virtual ICollection<Service> Services { get; set; }

        /// <summary>Gets or sets the salons that specialise in this category.</summary>
        public virtual ICollection<Salon> Salons { get; set; }
    }
}
