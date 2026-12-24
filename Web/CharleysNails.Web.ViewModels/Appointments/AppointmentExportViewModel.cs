// Web/CharleysNails.Web.ViewModels/Appointments/AppointmentExportViewModel.cs
namespace CharleysNails.Web.ViewModels.Appointments
{
    using System;

    /// <summary>
    /// An appointment and its review, for the customer's personal data download.
    /// </summary>
    public class AppointmentExportViewModel
    {
        /// <summary>
        /// Gets or sets the date and time of the appointment, in salon time.
        /// </summary>
        public DateTimeOffset ScheduledFor { get; set; }

        /// <summary>
        /// Gets or sets the name of the booked service.
        /// </summary>
        public string ServiceName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the appointment's status.
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether nail art was added.
        /// </summary>
        public bool HasNailArt { get; set; }

        /// <summary>
        /// Gets or sets the price when the appointment was booked.
        /// </summary>
        public decimal PriceAtBooking { get; set; }

        /// <summary>
        /// Gets or sets the number of stars given, or null if there is no review.
        /// </summary>
        public int? RatingValue { get; set; }

        /// <summary>
        /// Gets or sets the review text, or null if none was written.
        /// </summary>
        public string? ReviewText { get; set; }
    }
}
