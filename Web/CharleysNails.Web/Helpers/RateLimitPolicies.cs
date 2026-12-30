// Web/CharleysNails.Web/Helpers/RateLimitPolicies.cs
namespace CharleysNails.Web.Helpers
{
    /// <summary>
    /// Names and limits of the request rate-limit policies registered in Program.cs.
    /// </summary>
    public static class RateLimitPolicies
    {
        /// <summary>
        /// Policy for the anonymous slot-lookup endpoints the booking calendar calls.
        /// Partitioned by client IP address.
        /// </summary>
        public const string Availability = "availability";

        /// <summary>
        /// Policy for the booking POST. Partitioned by signed-in user.
        /// </summary>
        public const string Booking = "booking";

        /// <summary>
        /// Policy for the booking assistant. All visitors share one limit, because every message
        /// costs money. Each visitor also has a smaller limit, so one cannot use up the shared one.
        /// </summary>
        public const string BookingAssistant = "bookingAssistant";

        /// <summary>
        /// Slot lookups allowed per client per minute. One calendar view makes four
        /// requests, so this leaves room for normal browsing between months.
        /// </summary>
        public const int AvailabilityPermitsPerMinute = 120;

        /// <summary>
        /// Booking attempts allowed per user per minute.
        /// </summary>
        public const int BookingPermitsPerMinute = 10;

        /// <summary>
        /// Booking assistant messages allowed per minute across the whole site.
        /// </summary>
        public const int BookingAssistantPermitsPerMinute = 20;

        /// <summary>
        /// Booking assistant messages allowed per minute for each signed-in user, or for each IP
        /// address if signed out.
        /// </summary>
        public const int BookingAssistantPermitsPerVisitorPerMinute = 5;
    }
}
