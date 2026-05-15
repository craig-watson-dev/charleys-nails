namespace BeautyBooking.Web.ViewModels.Home
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the home page, displaying a selection of nail service categories.
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>Gets or sets the categories to display on the home page.</summary>
        public IEnumerable<IndexCategoryViewModel> Categories { get; set; }
    }
}
