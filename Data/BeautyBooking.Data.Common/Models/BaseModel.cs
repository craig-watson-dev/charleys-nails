// BeautyBooking.Data.Common.Models\BaseModel.cs //
namespace BeautyBooking.Data.Common.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Base class for all entities, providing a primary key and audit timestamps.
    /// </summary>
    /// <typeparam name="TKey">The type of the primary key.</typeparam>
    public abstract class BaseModel<TKey>
    {
        /// <summary>Gets or sets the primary key of the entity.</summary>
        [Key]
        public TKey Id { get; set; } = default!;

        /// <summary>Gets or sets the UTC date and time when the entity was created.</summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>Gets or sets the UTC date and time when the entity was last modified, or null if never modified.</summary>
        public DateTime? ModifiedOn { get; set; }
    }
}
