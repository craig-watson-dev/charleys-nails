namespace CharleysNails.Web.ViewModels.Salons
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for a lightweight list of salons, used in admin dropdowns and selection lists.
    /// </summary>
    public class SalonsSimpleListViewModel
    {
        /// <summary>Gets or sets the collection of salons to display.</summary>
        public IEnumerable<SalonSimpleViewModel> Salons { get; set; } = [];
    }
}
