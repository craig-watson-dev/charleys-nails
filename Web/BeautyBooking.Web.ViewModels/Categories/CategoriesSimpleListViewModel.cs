namespace BeautyBooking.Web.ViewModels.Categories
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for rendering a lightweight category list, such as in a sidebar or navigation component.
    /// </summary>
    public class CategoriesSimpleListViewModel
    {
        /// <summary>Gets or sets the collection of categories to display.</summary>
        public IEnumerable<CategorySimpleViewModel> Categories { get; set; }
    }
}
