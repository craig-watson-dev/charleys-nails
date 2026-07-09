// Web/CharleysNails.Web.ViewModels/Administration/ManageUserRolesViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for assigning and unassigning roles for one user.
    /// </summary>
    public class ManageUserRolesViewModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's display name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the available role assignment options.
        /// </summary>
        public ICollection<UserRoleAssignmentViewModel> Roles { get; set; } = new List<UserRoleAssignmentViewModel>();
    }
}
