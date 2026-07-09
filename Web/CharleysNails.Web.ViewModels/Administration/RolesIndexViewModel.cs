// Web/CharleysNails.Web.ViewModels/Administration/RolesIndexViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    using CharleysNails.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model for the administrator role management page.
    /// </summary>
    public class RolesIndexViewModel
    {
        /// <summary>
        /// Gets or sets the role creation input model.
        /// </summary>
        public RoleInputModel NewRole { get; set; } = new RoleInputModel();

        /// <summary>
        /// Gets or sets the available application roles.
        /// </summary>
        public PaginatedList<RoleListItemViewModel> Roles { get; set; } =
            new PaginatedList<RoleListItemViewModel>(
                new List<RoleListItemViewModel>(),
                0,
                1,
                PageSizesConstants.Roles);

        /// <summary>
        /// Gets or sets the user role administration model.
        /// </summary>
        public UserRolesIndexViewModel UserRoles { get; set; } = new UserRolesIndexViewModel();

        /// <summary>
        /// Gets or sets a value indicating whether the user roles section should be shown.
        /// </summary>
        public bool ShowUserRoles { get; set; }
    }
}
