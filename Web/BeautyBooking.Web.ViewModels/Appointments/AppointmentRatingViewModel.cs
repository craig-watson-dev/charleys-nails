namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System.ComponentModel.DataAnnotations;

    using BeautyBooking.Common;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// View model used for rating a salon after a past appointment.
    /// </summary>
    public class AppointmentRatingViewModel : IMapFrom<Appointment>
    {
        /// <summary>Gets or sets the unique appointment id.</summary>
        public string Id { get; set; }

        /// <summary>Gets or sets the id of the salon being rated.</summary>
        public string SalonId { get; set; }

        /// <summary>Gets or sets the name of the salon.</summary>
        public string SalonName { get; set; }

        /// <summary>Gets or sets the service category name associated with the salon.</summary>
        public string SalonCategoryName { get; set; }

        /// <summary>Gets or sets the city where the salon is located.</summary>
        public string SalonCityName { get; set; }

        /// <summary>Gets or sets the street address of the salon.</summary>
        public string SalonAddress { get; set; }

        /// <summary>Gets or sets the URL of the salon's image.</summary>
        public string SalonImageUrl { get; set; }

        /// <summary>Gets or sets whether the user has already rated this salon.</summary>
        public bool? IsSalonRatedByTheUser { get; set; }

        /// <summary>Gets or sets the rating value submitted by the user (1–5).</summary>
        [Required]
        [Range(1, 5, ErrorMessage = GlobalConstants.ErrorMessages.Rating)]
        public int RateValue { get; set; }
    }
}
