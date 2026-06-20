// CharleysNails.Data/Models/Common/BaseModel.cs
namespace CharleysNails.Data.Models.Common
{
    using System;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Base class for all entities, providing a primary key and audit timestamps.
    /// </summary>
    /// <remarks>
    /// Entities that support soft deletion should inherit <see cref="BaseDeletableModel{TKey}"/>
    /// instead. This base is for audited entities that are not soft-deletable.
    /// </remarks>
    /// <typeparam name="TKey">
    /// The type of the entity primary key.
    /// </typeparam>
    public abstract class BaseModel<TKey> : IAuditInfo
    {
        /// <summary>
        /// Gets or sets the primary key of the entity.
        /// </summary>
        [Key]
        public TKey Id { get; set; } = default!;

        /// <summary>
        /// Gets or sets the UTC date and time when the entity was created.
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the entity was last modified,
        /// or null if the entity has never been modified.
        /// </summary>
        public DateTime? ModifiedOn { get; set; }
    }
}
