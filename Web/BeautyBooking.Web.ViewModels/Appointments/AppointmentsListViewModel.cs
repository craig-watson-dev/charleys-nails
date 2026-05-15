namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the appointments list page, containing the current user's upcoming appointments.
    /// </summary>
    public class AppointmentsListViewModel
    {
        /// <summary>Gets or sets the collection of upcoming appointments to display.</summary>
        public IEnumerable<AppointmentViewModel> Appointments { get; set; }
    }
}
