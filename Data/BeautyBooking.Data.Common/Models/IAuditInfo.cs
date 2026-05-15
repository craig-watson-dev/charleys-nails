namespace BeautyBooking.Data.Common.Models
{
    using System;

    /// <summary>
    /// Marks an entity as having creation and modification timestamps.
    /// </summary>
    public interface IAuditInfo
    {
        /// <summary>Gets or sets the UTC date and time when the entity was created.</summary>
        DateTime CreatedOn { get; set; }

        /// <summary>Gets or sets the UTC date and time when the entity was last modified, or null if never modified.</summary>
        DateTime? ModifiedOn { get; set; }
    }
}
