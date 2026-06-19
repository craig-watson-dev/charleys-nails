// Web/CharleysNails.Web.ViewModels/Salons/SalonSimpleViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// Lightweight view model representing a salon in dropdowns
    /// and simple selection lists.
    /// </summary>
    public class SalonSimpleViewModel
    {
        /// <summary>
        /// Gets or sets the salon id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the salon display name.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }
}
