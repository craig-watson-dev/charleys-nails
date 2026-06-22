// Web/CharleysNails.Web.ViewModels/Salons/SalonsListViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing a collection of salons for display.
    /// </summary>
    public class SalonsListViewModel
    {
        /// <summary>
        /// Gets or sets the salons displayed on the page.
        /// </summary>
        public ICollection<SalonViewModel> Salons { get; set; } =
            new List<SalonViewModel>();
    }
}
