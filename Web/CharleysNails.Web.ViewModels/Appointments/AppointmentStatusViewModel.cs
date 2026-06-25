// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentStatusViewModel.cs

namespace CharleysNails.Web.ViewModels.Appointments
{
    /// <summary>
    /// View model representing a single appointment status option for filtering.
    /// </summary>
    public class AppointmentStatusViewModel
    {
        /// <summary>
        /// Gets or sets the status id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the status name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the display order used to sort status options.
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
