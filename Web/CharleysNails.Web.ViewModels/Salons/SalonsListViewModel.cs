namespace CharleysNails.Web.ViewModels.Salons
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for a non-paginated list of salons.
    /// </summary>
    public class SalonsListViewModel
    {
        /// <summary>Gets or sets the collection of salons to display.</summary>
        public IEnumerable<SalonViewModel> Salons { get; set; } = [];
    }
}
