namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System.Collections.Generic;

    /// <summary>
    /// View model for the appointments list page, containing the current user's upcoming appointments.
    /// </summary>
    public class AppointmentsListViewModel
    {
        public ICollection<AppointmentViewModel> Appointments { get; set; } = new List<AppointmentViewModel>();

        public bool HasConfirmedUpcoming { get; set; }

        public string MapEmbedSrc { get; set; } = string.Empty;
    }
}
