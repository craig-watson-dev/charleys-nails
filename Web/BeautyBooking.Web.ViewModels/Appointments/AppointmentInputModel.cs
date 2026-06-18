namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Data.Common;
    using BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes;

    /// <summary>
    /// Form input model for booking a new appointment.
    /// </summary>
    public class AppointmentInputModel
    {
        /// <summary>Gets or sets the id of the salon where the appointment will take place.</summary>
        [Required]
        public string SalonId { get; set; } = string.Empty;

        /// <summary>Gets or sets the id of the service to be performed.</summary>
        [Required]
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the appointment date string in the expected date format.</summary>
        [Required]
        [ValidateDateString(ErrorMessage = GlobalConstants.ErrorMessages.DateTime)]
        public string Date { get; set; } = string.Empty;

        /// <summary>Gets or sets the appointment time string in the expected time format.</summary>
        [Required]
        [ValidateTimeString(ErrorMessage = GlobalConstants.ErrorMessages.DateTime)]
        public string Time { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether gets or sets whether the nail art add-on (+30 min) was requested.</summary>
        public bool HasNailArt { get; set; }
    }
}
