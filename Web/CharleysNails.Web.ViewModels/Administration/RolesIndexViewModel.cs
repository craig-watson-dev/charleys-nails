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
    }
}
