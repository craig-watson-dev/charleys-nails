namespace BeautyBooking.Web.ViewModels.Categories
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the categories listing page, containing all available service categories.
    /// </summary>
    public class CategoriesListViewModel
    {
        /// <summary>Gets or sets the collection of categories to display.</summary>
        public IEnumerable<CategoryViewModel> Categories { get; set; }
    }
}
