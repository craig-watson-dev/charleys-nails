namespace BeautyBooking.Web.ViewModels.Categories
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// Lightweight view model for a category, used in dropdowns and simple filter lists.
    /// </summary>
    public class CategorySimpleViewModel : IMapFrom<Category>
    {
        /// <summary>Gets or sets the unique category id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the display name of the category.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the number of salons offering services in this category.</summary>
        public int SalonsCount { get; set; }
    }
}
