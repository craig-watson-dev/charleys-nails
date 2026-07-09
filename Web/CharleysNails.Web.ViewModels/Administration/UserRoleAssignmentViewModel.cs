// Web/CharleysNails.Web.ViewModels/Administration/UserRoleAssignmentViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    /// <summary>
    /// View model representing one role assignment option for a user.
    /// </summary>
    public class UserRoleAssignmentViewModel
    {
        /// <summary>
        /// Gets or sets the role name.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the user currently has this role.
        /// </summary>
        public bool IsAssigned { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this role assignment can be removed.
        /// </summary>
        public bool CanUnassign { get; set; }
    }
}
