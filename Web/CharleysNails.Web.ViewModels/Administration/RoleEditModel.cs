// Web/CharleysNails.Web.ViewModels/Administration/RoleEditModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Input model for editing application roles.
    /// </summary>
    public class RoleEditModel
    {
        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        [Required]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the role name.
        /// </summary>
        [Required]
        [StringLength(256, MinimumLength = 2)]
        [Display(Name = "Role name")]
        public string Name { get; set; } = string.Empty;
    }
}
