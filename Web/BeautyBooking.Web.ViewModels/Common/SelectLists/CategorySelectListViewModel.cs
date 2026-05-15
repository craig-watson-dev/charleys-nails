namespace BeautyBooking.Web.ViewModels.Common.SelectLists
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model for a category entry in an HTML select list, providing id and name only.
    /// </summary>
    public class CategorySelectListViewModel : IMapFrom<Category>
    {
        /// <summary>Gets or sets the category id used as the option value.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the category name used as the option label.</summary>
        public string Name { get; set; }
    }
}
