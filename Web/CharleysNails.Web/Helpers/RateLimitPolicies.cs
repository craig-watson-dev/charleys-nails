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
        /// Slot lookups allowed per client per minute. One calendar view makes four
        /// requests, so this leaves room for normal browsing between months.
        /// </summary>
        public const int AvailabilityPermitsPerMinute = 120;

        /// <summary>
        /// Booking attempts allowed per user per minute.
        /// </summary>
        public const int BookingPermitsPerMinute = 10;
    }
}
