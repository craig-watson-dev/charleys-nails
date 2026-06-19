// Web/CharleysNails.Web.ViewModels/Salons/SalonsSimpleListViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing a lightweight collection of salons
    /// used in dropdowns and selection lists.
    /// </summary>
    public class SalonsSimpleListViewModel
    {
        /// <summary>
        /// Gets or sets the salons displayed in the selection list.
        /// </summary>
        public ICollection<SalonSimpleViewModel> Salons { get; set; } =
            new List<SalonSimpleViewModel>();
    }
}
