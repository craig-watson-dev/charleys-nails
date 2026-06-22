// Web/CharleysNails.Web.ViewModels/Home/IndexServiceViewModel.cs
namespace CharleysNails.Web.ViewModels.Home
{
    /// <summary>
    /// View model representing a featured service displayed on the home page.
    /// </summary>
    public class IndexServiceViewModel
    {
        /// <summary>
        /// Gets or sets the service description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service image URL.
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service display name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the service id.
        /// </summary>
        public int ServiceId { get; set; }
    }
}
