// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentDetailsViewModel.cs

namespace CharleysNails.Web.ViewModels.Appointments
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Detailed view model for a single appointment shown on the staff details page,
    /// including full client and service information together with the set of status
    /// changes currently permitted by the time-based transition rules.
    /// </summary>
    public class AppointmentDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the appointment workflow status name.
        /// </summary>
        public string AppointmentStatusName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the status names the appointment may currently be changed to,
        /// as determined by the time-based transition rules. Empty when the appointment is locked.
        /// </summary>
        public IEnumerable<string> AvailableStatuses { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets a value indicating whether the nail art add-on was booked.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>
        /// Gets or sets the appointment id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the appointment's start time has passed.
        /// Set from the application clock, because times are stored as Pacific wall-clock time
        /// and must not be compared with the server's or browser's own clock.
        /// </summary>
        public bool IsPast { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the appointment has ended, so that a change to
        /// its status is final. <see cref="IsPast"/> is already true once it has started.
        /// </summary>
        public bool HasEnded { get; set; }

        /// <summary>
        /// Gets or sets the price charged at the time of booking.
        /// </summary>
        public decimal PriceAtBooking { get; set; }

        /// <summary>
        /// Gets or sets the rating value submitted for this appointment, or null if none exists.
        /// </summary>
        public int? RatingValue { get; set; }

        /// <summary>
        /// Gets or sets the written review submitted for this appointment, or null if none exists.
        /// </summary>
        public string? ReviewText { get; set; }

        /// <summary>
        /// Gets or sets the scheduled date and time of the appointment.
        /// </summary>
        public DateTimeOffset ScheduledFor { get; set; }

        /// <summary>
        /// Gets or sets the cached average rating of the booked service.
        /// </summary>
        public decimal ServiceAverageRating { get; set; }

        /// <summary>
        /// Gets or sets the description of the booked service.
        /// </summary>
        public string ServiceDescription { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the base duration of the booked service in minutes.
        /// </summary>
        public int ServiceDurationMinutes { get; set; }

        /// <summary>
        /// Gets or sets the id of the booked service.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Gets or sets the image URL of the booked service.
        /// </summary>
        public string ServiceImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the booked service is currently available.
        /// </summary>
        public bool ServiceIsAvailable { get; set; }

        /// <summary>
        /// Gets or sets the name of the booked service.
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the current catalogue price of the booked service.
        /// </summary>
        public decimal ServicePrice { get; set; }

        /// <summary>
        /// Gets or sets the number of reviews recorded for the booked service.
        /// </summary>
        public int ServiceReviewCount { get; set; }

        /// <summary>
        /// Gets or sets the email address of the client who booked the appointment.
        /// </summary>
        public string UserEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name of the client who booked the appointment.
        /// </summary>
        public string UserFirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of the client who booked the appointment.
        /// </summary>
        public string UserLastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the phone number of the client, or null if none is on file.
        /// </summary>
        public string? UserPhoneNumber { get; set; }
    }
}
