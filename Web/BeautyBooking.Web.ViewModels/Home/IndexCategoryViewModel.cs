namespace BeautyBooking.Web.ViewModels.Home
{

    /// <summary>
    /// Lightweight category view model used on the home page category showcase.
    /// </summary>
    public class IndexCategoryViewModel
    {
        /// <summary>Gets or sets the display name of the category.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the short description of the category.</summary>
        public string Description { get; set; }

        /// <summary>Gets or sets the URL of the category's representative image.</summary>
        public string ImageUrl { get; set; }
    }
}
