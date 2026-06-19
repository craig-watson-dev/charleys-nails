// Data/CharleysNails.Data/Models/Salon.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a nail salon location.
    /// </summary>
    public class Salon : BaseModel<int>, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets the salon name.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon street address.
        /// </summary>
        [Required]
        [MaxLength(GlobalConstants.DataValidations.AddressMaxLength)]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the city where the salon is located.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.CityMaxLength)]
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon contact phone number.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.PhoneMaxLength)]
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon contact email address.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.EmailMaxLength)]
        public string ContactEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the salon image URL.
        /// </summary>
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the salon has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the salon was soft-deleted,
        /// or null if the salon has not been deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }
    }
}
