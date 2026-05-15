namespace BeautyBooking.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Represents a city in which one or more salons are located.
    /// </summary>
    public class City : BaseDeletableModel<int>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="City"/> with an empty salons collection.
        /// </summary>
        public City()
        {
            this.Salons = new HashSet<Salon>();
        }

        /// <summary>Gets or sets the city name (max 40 characters).</summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>Gets or sets the salons located in this city.</summary>
        public virtual ICollection<Salon> Salons { get; set; }
    }
}
