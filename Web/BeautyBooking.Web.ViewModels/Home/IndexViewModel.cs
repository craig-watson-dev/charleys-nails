namespace BeautyBooking.Web.ViewModels.Home
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the home page, displaying available services for the booking carousel.
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>Gets or sets the available services to display in the home page carousel.</summary>
        public ICollection<IndexServiceViewModel> AvailableServices { get; set; } = new List<IndexServiceViewModel>();
    }
}
