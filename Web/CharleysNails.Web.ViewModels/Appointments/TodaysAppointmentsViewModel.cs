// Web/CharleysNails.Web.ViewModels/Appointments/TodaysAppointmentsViewModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// View model containing appointment data for the administration
    /// "Today's Appointments" page.
    /// </summary>
    public class TodaysAppointmentsViewModel
    {
        /// <summary>
        /// Gets or sets the appointments scheduled for the selected date.
        /// </summary>
        public ICollection<AppointmentViewModel> Appointments { get; set; } =
            new List<AppointmentViewModel>();

        /// <summary>
        /// Gets or sets the selected appointment date.
        /// </summary>
        public DateOnly SelectedDate { get; set; }
    }
}
