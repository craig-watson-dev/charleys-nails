// Web/CharleysNails.Web.ViewModels/Administration/UserRolesUserViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    /// <summary>
    /// View model representing a user in the user role administration list.
    /// </summary>
    public class UserRolesUserViewModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's display name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's assigned role names.
        /// </summary>
        public ICollection<string> Roles { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the available role assignment options for this user.
        /// </summary>
        public ICollection<UserRoleAssignmentViewModel> RoleAssignments { get; set; } =
            new List<UserRoleAssignmentViewModel>();
    }
}
