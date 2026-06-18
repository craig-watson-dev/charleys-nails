namespace BeautyBooking.Web.ViewModels.Appointments
{
    using System;

    /// <summary>
    /// View model representing a single upcoming appointment for display in the appointments list.
    /// </summary>
    public class AppointmentViewModel
    {
        /// <summary>Gets or sets the unique appointment id.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the scheduled date and time of the appointment.</summary>
        public DateTimeOffset DateTime { get; set; }

        /// <summary>Gets or sets the email address of the user who booked the appointment.</summary>
        public string UserEmail { get; set; } = string.Empty;

        /// <summary>Gets or sets the first name of the user who booked the appointment, or null if not set.</summary>
        public string UserFirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets the id of the salon.</summary>
        public string SalonId { get; set; } = string.Empty;

        /// <summary>Gets or sets the name of the salon.</summary>
        public string SalonName { get; set; } = string.Empty;

        /// <summary>Gets or sets the city where the salon is located.</summary>
        public string SalonCityName { get; set; } = string.Empty;

        /// <summary>Gets or sets the street address of the salon.</summary>
        public string SalonAddress { get; set; } = string.Empty;

        /// <summary>Gets or sets the id of the service booked.</summary>
        public int ServiceId { get; set; }

        /// <summary>Gets or sets the name of the service booked.</summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether gets or sets whether the appointment has been confirmed by the salon.</summary>
        public bool Confirmed { get; set; }

        /// <summary>Gets or sets a value indicating whether gets or sets whether the nail art add-on (+30 min) was booked.</summary>
        public bool HasNailArt { get; set; }

        /// <summary>Gets or sets the base service duration in minutes (excluding nail art add-on).</summary>
        public int ServiceDurationMinutes { get; set; }

        /// <summary>Gets or sets a value indicating whether gets or sets whether the user has already submitted a rating for this salon.</summary>
        public bool IsSalonRatedByTheUser { get; set; }
    }
}
