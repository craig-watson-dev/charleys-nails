namespace BeautyBooking.Web.ViewModels.Services
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the services listing page in the admin area.
    /// </summary>
    public class ServicesListViewModel
    {
        /// <summary>Gets or sets the collection of services to display.</summary>
        public IEnumerable<ServiceViewModel> Services { get; set; }
    }
}
