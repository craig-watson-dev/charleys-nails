// Services/CharleysNails.Services.Data/Appointments/AppointmentDuration.cs
namespace CharleysNails.Services.Data.Appointments
{
    using CharleysNails.Data.Common;

    /// <summary>
    /// Calculates how long an appointment lasts. Used both to find free slots and to decide
    /// whether an appointment is over, so the two can never disagree.
    /// </summary>
    public static class AppointmentDuration
    {
        /// <summary>
        /// Gets the total appointment length: the service itself plus any nail-art time.
        /// </summary>
        /// <param name="serviceDurationMinutes">The base service duration in minutes.</param>
        /// <param name="hasNailArt">Whether the nail art add-on was booked.</param>
        /// <returns>The total duration in minutes.</returns>
        public static int GetTotalMinutes(int serviceDurationMinutes, bool hasNailArt)
            => serviceDurationMinutes +
                (hasNailArt ? GlobalConstants.AppointmentSettings.NailArtExtraDurationMinutes : 0);
    }
}
