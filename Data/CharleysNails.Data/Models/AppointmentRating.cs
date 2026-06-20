// Data/CharleysNails.Data/Models/AppointmentRating.cs
namespace CharleysNails.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Represents a user-submitted rating and review for a completed appointment.
    /// </summary>
    public class AppointmentRating : BaseDeletableModel<int>
    {
        /// <summary>
        /// Gets or sets the id of the appointment being rated.
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// Gets or sets the numeric rating value submitted by the user.
        /// </summary>
        [Range(1, 5, ErrorMessage = GlobalConstants.ErrorMessages.Rating)]
        public byte RatingValue { get; set; }

        /// <summary>
        /// Gets or sets the optional written review submitted by the user.
        /// </summary>
        [MaxLength(GlobalConstants.DataValidations.ReviewTextMaxLength)]
        public string? ReviewText { get; set; }

        /// <summary>
        /// Gets or sets the appointment associated with this rating.
        /// </summary>
        public virtual Appointment Appointment { get; set; } = null!;
    }
}
