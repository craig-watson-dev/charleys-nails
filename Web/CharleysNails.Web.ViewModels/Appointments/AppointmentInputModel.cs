// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentInputModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;

    /// <summary>
    /// Input model used when booking a new appointment.
    /// </summary>
    public class AppointmentInputModel
    {
        /// <summary>
        /// Gets or sets the appointment date string.
        /// </summary>
        [Required(ErrorMessage = "Please choose a date.")]
        [ValidateDateString(ErrorMessage = GlobalConstants.ErrorMessages.DateTime)]
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the nail art add-on was requested.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>
        /// Gets or sets the id of the selected service.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Please select a service.")]
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the appointment time string.
        /// </summary>
        [Required(ErrorMessage = "Please choose an available time.")]
        [ValidateTimeString(ErrorMessage = GlobalConstants.ErrorMessages.DateTime)]
        public string Time { get; set; } = string.Empty;
    }
}
