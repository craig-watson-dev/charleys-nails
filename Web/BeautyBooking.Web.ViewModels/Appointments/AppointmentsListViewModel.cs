namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the appointments list page, containing the current user's upcoming appointments.
    /// </summary>
    public class AppointmentsListViewModel
    {
        public IEnumerable<AppointmentViewModel> Appointments { get; set; }

        public bool HasConfirmedUpcoming { get; set; }

        public string MapEmbedSrc { get; set; }
    }
}
