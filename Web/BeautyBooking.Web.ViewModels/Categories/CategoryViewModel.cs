namespace BeautyBooking.Web.ViewModels.Categories
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a service category with full details for the categories listing page.
    /// </summary>
    public class CategoryViewModel : IMapFrom<Category>
    {
        /// <summary>Gets or sets the unique category id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the display name of the category.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the description of the category.</summary>
        public string Description { get; set; }

        /// <summary>Gets or sets the URL of the category's representative image.</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the number of salons offering services in this category.</summary>
        public int SalonsCount { get; set; }

        /// <summary>Gets or sets the number of services belonging to this category.</summary>
        public int ServicesCount { get; set; }
    }
}
