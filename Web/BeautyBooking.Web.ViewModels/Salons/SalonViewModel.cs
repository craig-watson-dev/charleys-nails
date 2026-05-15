namespace BeautyBooking.Web.ViewModels.Salons
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a salon with full details for the salon listing and search pages.
    /// </summary>
    public class SalonViewModel : IMapFrom<Salon>
    {
        /// <summary>Gets or sets the unique salon id.</summary>
        public string Id { get; set; }

        /// <summary>Gets or sets the display name of the salon.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the URL of the salon's representative image.</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the id of the category this salon specialises in.</summary>
        public int CategoryId { get; set; }

        /// <summary>Gets or sets the name of the category this salon specialises in.</summary>
        public string CategoryName { get; set; }

        /// <summary>Gets or sets the name of the city where the salon is located.</summary>
        public string CityName { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        public string Address { get; set; }

        /// <summary>Gets or sets the average star rating for the salon.</summary>
        public double Rating { get; set; }

        /// <summary>Gets or sets the total number of users who have rated the salon.</summary>
        public int RatersCount { get; set; }

        /// <summary>Gets or sets the total number of appointments booked at this salon.</summary>
        public int AppointmentsCount { get; set; }
    }
}
