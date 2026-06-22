// Web/CharleysNails.Web.ViewModels/Salons/SalonsPaginatedListViewModel.cs
namespace CharleysNails.Web.ViewModels.Salons
{
    using CharleysNails.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model containing a paginated collection of salons.
    /// </summary>
    public class SalonsPaginatedListViewModel
    {
        /// <summary>
        /// Gets or sets the paginated salons collection.
        /// </summary>
        public PaginatedList<SalonViewModel> Salons { get; set; } = default!;
    }
}
