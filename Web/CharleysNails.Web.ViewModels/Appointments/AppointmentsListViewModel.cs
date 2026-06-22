// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentsListViewModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing appointment list data for the appointments page.
    /// </summary>
    public class AppointmentsListViewModel
    {
        /// <summary>
        /// Gets or sets the appointments displayed on the page.
        /// </summary>
        public ICollection<AppointmentViewModel> Appointments { get; set; } =
            new List<AppointmentViewModel>();

        /// <summary>
        /// Gets or sets a value indicating whether the user has any confirmed upcoming appointments.
        /// </summary>
        public bool HasConfirmedUpcoming { get; set; }

        /// <summary>
        /// Gets or sets the embedded Google Maps source URL.
        /// </summary>
        public string MapEmbedSrc { get; set; } = string.Empty;
    }
}
