// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentsListViewModel.cs

namespace CharleysNails.Web.ViewModels.Appointments
{
    using System.Collections.Generic;

    /// <summary>
    /// Page-level view model for the staff appointments list, combining the
    /// appointment rows with the set of statuses available for filtering.
    /// </summary>
    public class AppointmentsListViewModel
    {
        /// <summary>
        /// Gets or sets the appointments to display.
        /// </summary>
        public IEnumerable<AppointmentViewModel> Appointments { get; set; } = new List<AppointmentViewModel>();

        /// <summary>
        /// Gets or sets the statuses available for the filter dropdown, ordered by display order.
        /// </summary>
        public IEnumerable<AppointmentStatusViewModel> Statuses { get; set; } = new List<AppointmentStatusViewModel>();
    }
}
