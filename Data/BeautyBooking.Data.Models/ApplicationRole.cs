// ReSharper disable VirtualMemberCallInConstructor
namespace BeautyBooking.Data.Models
{
    using System;

    using BeautyBooking.Data.Common.Models;

    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Represents an application role, extending <see cref="IdentityRole"/> with audit and soft-delete support.
    /// </summary>
    public class ApplicationRole : IdentityRole, IAuditInfo, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ApplicationRole"/> with no name.
        /// </summary>
        public ApplicationRole()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ApplicationRole"/> with the given name and a generated GUID id.
        /// </summary>
        /// <param name="name">The role name.</param>
        public ApplicationRole(string name)
            : base(name)
        {
            this.Id = Guid.NewGuid().ToString();
        }

        /// <summary>Gets or sets the UTC date and time when the role was created.</summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>Gets or sets the UTC date and time when the role was last modified, or null if never modified.</summary>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>Gets or sets a value indicating whether the role has been soft-deleted.</summary>
        public bool IsDeleted { get; set; }

        /// <summary>Gets or sets the UTC date and time when the role was soft-deleted, or null if not deleted.</summary>
        public DateTime? DeletedOn { get; set; }
    }
}
