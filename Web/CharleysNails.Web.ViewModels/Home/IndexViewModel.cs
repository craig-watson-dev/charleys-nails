// Web/CharleysNails.Web.ViewModels/Home/IndexViewModel.cs
namespace CharleysNails.Web.ViewModels.Home
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing data displayed on the home page.
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>
        /// Gets or sets the featured services displayed in the home page carousel.
        /// </summary>
        public ICollection<IndexServiceViewModel> AvailableServices { get; set; } =
            new List<IndexServiceViewModel>();
    }
}
