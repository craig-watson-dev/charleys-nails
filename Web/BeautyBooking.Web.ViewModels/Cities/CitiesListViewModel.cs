namespace BeautyBooking.Web.ViewModels.Cities
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the cities listing page.
    /// </summary>
    public class CitiesListViewModel
    {
        /// <summary>Gets or sets the collection of cities to display.</summary>
        public IEnumerable<CityViewModel> Cities { get; set; }
    }
}
