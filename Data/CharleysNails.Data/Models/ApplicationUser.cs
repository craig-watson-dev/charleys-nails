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
    public class ApplicationUser : IdentityUser, IAuditInfo, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUser"/> class.
        /// </summary>
        public ApplicationUser()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Gets or sets the user's first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's last name.
        /// </summary>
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
