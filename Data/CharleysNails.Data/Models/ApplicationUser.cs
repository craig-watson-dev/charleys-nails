// CharleysNails.Data/Models/ApplicationUser.cs
namespace CharleysNails.Data.Models
{
    using System;
    using System.Collections.Generic;

    using CharleysNails.Data.Models.Common;
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Represents an application user with Identity support, audit information,
    /// soft deletion, and domain navigation properties.
    /// </summary>
    /// <remarks>
    /// The audit and soft-delete properties are implemented directly on this class
    /// rather than inherited from <see cref="BaseDeletableModel{TKey}"/>, because the
    /// class must inherit <see cref="IdentityUser"/> and C# permits only one base class.
    /// </remarks>
    public class ApplicationUser : IdentityUser, IAuditInfo, IDeletableEntity
    {
        /// <summary>
        /// Gets or sets the user's first name.
        /// </summary>
        [PersonalData]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's last name.
        /// </summary>
        [PersonalData]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC date and time when the user was created.
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the user was last modified, or null if never modified.
        /// </summary>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user has been soft-deleted.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets the UTC date and time when the user was soft-deleted, or null if not deleted.
        /// </summary>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the blog posts authored by this user.
        /// </summary>
        public virtual ICollection<BlogPost> BlogPosts { get; set; } = new HashSet<BlogPost>();

        /// <summary>
        /// Gets or sets the appointments booked by this user.
        /// </summary>
        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
