// Web/CharleysNails.Web.ViewModels/Administration/RoleInputModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Input model for creating application roles.
    /// </summary>
    public class RoleInputModel
    {
        /// <summary>
        /// Gets or sets the role name.
        /// </summary>
        [Required]
        [StringLength(256, MinimumLength = 2)]
        [Display(Name = "Role name")]
        public string Name { get; set; } = string.Empty;
    }
}
