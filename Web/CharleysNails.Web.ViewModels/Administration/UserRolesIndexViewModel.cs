// Web/CharleysNails.Web.ViewModels/Administration/UserRolesIndexViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    using CharleysNails.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model for the user role administration page.
    /// </summary>
    public class UserRolesIndexViewModel
    {
        /// <summary>
        /// Gets or sets the users available for role management.
        /// </summary>
        public PaginatedList<UserRolesUserViewModel> Users { get; set; } =
            new PaginatedList<UserRolesUserViewModel>(
                new List<UserRolesUserViewModel>(),
                0,
                1,
                PageSizesConstants.UserRoles);

        /// <summary>
        /// Gets or sets the available role names for filtering.
        /// </summary>
        public ICollection<string> RoleNames { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the email search filter.
        /// </summary>
        public string EmailFilter { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the selected role filter.
        /// </summary>
        public string RoleFilter { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user id whose role assignment panel should be open.
        /// </summary>
        public string OpenUserId { get; set; } = string.Empty;
    }
}
