// BeautyBooking.Data.Common.Models\BaseDeletableModel.cs //
namespace BeautyBooking.Data.Models.Common
{
    using System;

    /// <summary>
    /// Base class for entities that support soft deletion, extending <see cref="BaseModel{TKey}"/> with <see cref="IDeletableEntity"/>.
    /// </summary>
    /// <typeparam name="TKey">The type of the primary key.</typeparam>
    public abstract class BaseDeletableModel<TKey> : BaseModel<TKey>, IDeletableEntity
    {
        /// <summary>Gets or sets a value indicating whether the entity has been soft-deleted.</summary>
        public bool IsDeleted { get; set; }

        /// <summary>Gets or sets the UTC date and time when the entity was soft-deleted, or null if not deleted.</summary>
        public DateTime? DeletedOn { get; set; }
    }
}
