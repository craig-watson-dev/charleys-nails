// Web/CharleysNails.Web/Helpers/AppointmentStatusStyles.cs
namespace CharleysNails.Web.Helpers
{
    using CharleysNails.Data.Common;

    /// <summary>
    /// The brand classes for each appointment status; the colours are in <c>Brand.css</c>.
    /// </summary>
    public static class AppointmentStatusStyles
    {
        /// <summary>
        /// Gets the class for a status badge.
        /// </summary>
        /// <param name="statusName">The status name.</param>
        /// <returns>The badge class.</returns>
        public static string GetBadgeClass(string statusName)
            => statusName switch
            {
                GlobalConstants.AppointmentStatuses.Confirmed => "badge-brand-confirmed",
                GlobalConstants.AppointmentStatuses.Declined => "badge-brand-declined",
                GlobalConstants.AppointmentStatuses.Completed => "badge-brand-completed",
                GlobalConstants.AppointmentStatuses.Cancelled => "badge-brand-cancelled",
                GlobalConstants.AppointmentStatuses.NoShow => "badge-brand-no-show",
                _ => "badge-brand-pending",
            };

        /// <summary>
        /// Gets the class for the button that changes an appointment to a status.
        /// </summary>
        /// <param name="statusName">The status name.</param>
        /// <returns>The button class.</returns>
        public static string GetButtonClass(string statusName)
            => statusName switch
            {
                GlobalConstants.AppointmentStatuses.Confirmed => "btn-brand-confirm",
                GlobalConstants.AppointmentStatuses.Declined => "btn-brand-decline",
                GlobalConstants.AppointmentStatuses.Cancelled => "btn-brand-cancel",
                GlobalConstants.AppointmentStatuses.NoShow => "btn-brand-no-show",
                _ => "btn-brand-info",
            };
    }
}
