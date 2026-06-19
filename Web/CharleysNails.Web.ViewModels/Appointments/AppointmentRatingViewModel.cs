// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentRatingViewModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;

    /// <summary>
    /// View model used to submit a rating for a completed appointment.
    /// </summary>
    public class AppointmentRatingViewModel
    {
        /// <summary>
        /// Gets or sets the appointment id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the rating value submitted by the user.
        /// </summary>
        [Required]
        [Range(1, 5, ErrorMessage = GlobalConstants.ErrorMessages.Rating)]
        public int RateValue { get; set; }
    }
}
