namespace BeautyBooking.Web.ViewModels.Cities
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a city for display on the cities listing page.
    /// </summary>
    public class CityViewModel : IMapFrom<City>
    {
        /// <summary>Gets or sets the unique city id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the name of the city.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the number of salons located in this city.</summary>
        public int SalonsCount { get; set; }
    }
}
