// Web/CharleysNails.Web.ViewModels/Administration/RoleListItemViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    /// <summary>
    /// View model representing a role in the administration role list.
    /// </summary>
    public class RoleListItemViewModel
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the role name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the number of users assigned to the role.
        /// </summary>
        public int UsersCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the role can be edited.
        /// </summary>
        public bool CanEdit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the role can be deleted.
        /// </summary>
        public bool CanDelete { get; set; }
    }
}
