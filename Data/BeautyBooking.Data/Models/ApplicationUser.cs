// ReSharper disable VirtualMemberCallInConstructor
namespace BeautyBooking.Data.Models
{
    using System;
    using System.Collections.Generic;

    using BeautyBooking.Data.Models.Common;
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Represents an application user, extending <see cref="IdentityUser"/> with audit info, soft deletion, and domain navigation properties.
    /// </summary>
    public class ApplicationUser : IdentityUser, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of <see cref="ApplicationUser"/> with a generated GUID id and empty navigation collections.
        /// </summary>
        public ApplicationUser()
        {
            this.Id = Guid.NewGuid().ToString();
            this.Roles = new HashSet<IdentityUserRole<string>>();
            this.Claims = new HashSet<IdentityUserClaim<string>>();
            this.Logins = new HashSet<IdentityUserLogin<string>>();
            this.Appointments = new HashSet<Appointment>();
            this.Salons = new HashSet<Salon>();
        }

        /// <summary>Gets or sets the UTC date and time when the user was created.</summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>Gets or sets the UTC date and time when the user was last modified, or null if never modified.</summary>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>Gets or sets a value indicating whether the user has been soft-deleted.</summary>
        public bool IsDeleted { get; set; }

        /// <summary>Gets or sets the UTC date and time when the user was soft-deleted, or null if not deleted.</summary>
        public DateTime? DeletedOn { get; set; }

        /// <summary>Gets or sets the user's first name, or null for accounts created before this field was added.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets the user's last name, or null for accounts created before this field was added.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Gets or sets the roles assigned to this user.</summary>
        public virtual ICollection<IdentityUserRole<string>> Roles { get; set; }

        /// <summary>Gets or sets the claims associated with this user.</summary>
        public virtual ICollection<IdentityUserClaim<string>> Claims { get; set; }

        /// <summary>Gets or sets the external logins associated with this user.</summary>
        public virtual ICollection<IdentityUserLogin<string>> Logins { get; set; }

        /// <summary>Gets or sets the appointments booked by this user.</summary>
        public virtual ICollection<Appointment> Appointments { get; set; }

        /// <summary>Gets or sets the salons owned by this user.</summary>
        public virtual ICollection<Salon> Salons { get; set; }
    }
}
