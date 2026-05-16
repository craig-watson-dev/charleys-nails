namespace BeautyBooking.Web.ViewModels.Common.SelectLists
{

    /// <summary>
    /// View model for a city entry in an HTML select list, providing id and name only.
    /// </summary>
    public class CitySelectListViewModel
    {
        /// <summary>Gets or sets the city id used as the option value.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the city name used as the option label.</summary>
        public string Name { get; set; }
    }
}
