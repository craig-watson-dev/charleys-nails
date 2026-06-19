// CharleysNails.Data/Models/Common/IAuditInfo.cs
namespace CharleysNails.Data.Models.Common
{
    using System;

    /// <summary>
    /// Marks an entity as supporting automatic audit timestamps.
    /// </summary>
    public interface IAuditInfo
    {
        /// <summary>
        /// Gets or sets the UTC date and time when the entity was created.
        /// </summary>
        DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the entity was last modified,
        /// or null if the entity has never been modified.
        /// </summary>
        DateTime? ModifiedOn { get; set; }
    }
}
