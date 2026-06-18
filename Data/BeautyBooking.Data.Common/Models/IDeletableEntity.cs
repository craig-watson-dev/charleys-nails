// BeautyBooking.Data.Common\Models\IDeletableEntity.cs //
namespace BeautyBooking.Data.Common.Models
{
    using System;

    /// <summary>
    /// Marks an entity as supporting soft deletion.
    /// </summary>
    public interface IDeletableEntity
    {
        /// <summary>Gets or sets a value indicating whether the entity has been soft-deleted.</summary>
        bool IsDeleted { get; set; }

        /// <summary>Gets or sets the UTC date and time when the entity was soft-deleted, or null if not deleted.</summary>
        DateTime? DeletedOn { get; set; }
    }
}
