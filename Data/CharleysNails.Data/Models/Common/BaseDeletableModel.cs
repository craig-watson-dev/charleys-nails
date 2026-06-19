// CharleysNails.Data/Models/Common/BaseDeletableModel.cs
namespace CharleysNails.Data.Models.Common
{
    using System;

    /// <summary>
    /// Base class for entities that support soft deletion.
    /// </summary>
    /// <typeparam name="TKey">
    /// The type of the entity primary key.
    /// </typeparam>
    public abstract class BaseDeletableModel<TKey> : BaseModel<TKey>, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets a value indicating whether the entity has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the entity was soft-deleted,
        /// or null if the entity has not been deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }
    }
}
