namespace BeautyBooking.Web.ViewModels.Salons
{
    using BeautyBooking.Web.ViewModels.Common.Pagination;

    /// <summary>
    /// View model for the paginated salon listing and search page.
    /// </summary>
    public class SalonsPaginatedListViewModel
    {
        /// <summary>Gets or sets the paginated collection of salons.</summary>
        public PaginatedList<SalonViewModel> Salons { get; set; }
    }
}
