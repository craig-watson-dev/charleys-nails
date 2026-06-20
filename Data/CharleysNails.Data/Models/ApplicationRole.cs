// CharleysNails.Data/Models/ApplicationRole.cs
namespace CharleysNails.Data.Models
{
    using System;

    using CharleysNails.Data.Models.Common;
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Represents an authorization role with audit and soft-delete support.
    /// </summary>
    /// <remarks>
    /// The audit and soft-delete properties are implemented directly on this class
    /// rather than inherited from <see cref="BaseDeletableModel{TKey}"/>, because the
    /// class must inherit <see cref="IdentityRole"/> and C# permits only one base class.
    /// </remarks>
    public class ApplicationRole : IdentityRole, IAuditInfo, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationRole"/> class.
        /// </summary>
        public ApplicationRole()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationRole"/> class with the given role name.
        /// </summary>
        /// <param name="name">The role name.</param>
        public ApplicationRole(string name)
            : base(name)
        {
        }

        /// <summary>
        /// Gets or sets the UTC date and time when the role was created.
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the role was last modified, or null if never modified.
        /// </summary>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the role has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the role was soft-deleted, or null if not deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }
    }
}
