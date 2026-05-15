namespace BeautyBooking.Web.ViewModels.Services
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model representing a nail service with full details for admin management views.
    /// </summary>
    public class ServiceViewModel : IMapFrom<Service>
    {
        /// <summary>Gets or sets the unique service id.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the display name of the service.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the description of the service.</summary>
        public string Description { get; set; }

        /// <summary>Gets or sets the name of the category this service belongs to.</summary>
        public string CategoryName { get; set; }

        /// <summary>Gets or sets the URL of the service's representative image.</summary>
        public string ImageUrl { get; set; }

        /// <summary>Gets or sets the number of salons offering this service.</summary>
        public int SalonsCount { get; set; }

        /// <summary>Gets or sets the total number of appointments booked for this service.</summary>
        public int AppointmentsCount { get; set; }
    }
}
