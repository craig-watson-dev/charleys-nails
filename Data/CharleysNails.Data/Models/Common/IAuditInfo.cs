// CharleysNails.Data.Common.Models\IAuditInfo.cs //
namespace CharleysNails.Data.Models.Common
{
    using System;

    /// <summary>
    /// Marks an entity as supporting automatic audit timestamps.
    ///
    /// Entities implementing this interface contain:
    /// <list type="bullet">
    /// <item>
    /// <description>
    /// <see cref="CreatedOn"/> — the UTC date and time the entity was created.
    /// </description>
    /// </item>
    /// <item>
    /// <description>
    /// <see cref="ModifiedOn"/> — the UTC date and time the entity was last modified.
    /// </description>
    /// </item>
    /// </list>
    ///
    /// The <see cref="ApplicationDbContext"/> uses this interface to
    /// automatically apply audit timestamps during SaveChanges operations.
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
