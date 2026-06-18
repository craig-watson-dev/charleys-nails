namespace CharleysNails.Web.ViewModels.Appointments
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// View model for the admin "today's appointments" page.
    /// </summary>
    public class TodaysAppointmentsViewModel
    {
        /// <summary>Gets or sets the date being displayed.</summary>
        public DateOnly SelectedDate { get; set; }

        /// <summary>Gets or sets the appointments booked for <see cref="SelectedDate"/>, ordered by start time.</summary>
        public ICollection<AppointmentViewModel> Appointments { get; set; } = new List<AppointmentViewModel>();
    }
}
