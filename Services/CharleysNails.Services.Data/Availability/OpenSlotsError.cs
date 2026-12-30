namespace CharleysNails.Services.Data.Availability
{
    /// <summary>
    /// Why a search for open slots was not run.
    /// </summary>
    public enum OpenSlotsError
    {
        /// <summary>
        /// The hours are outside 0 to 23, or the first is not before the second.
        /// </summary>
        InvalidHours,

        /// <summary>
        /// The date is before today in Pacific time.
        /// </summary>
        DateInPast,

        /// <summary>
        /// The date is further ahead than a search may look.
        /// </summary>
        DateTooFarAhead,

        /// <summary>
        /// The salon is closed that day.
        /// </summary>
        Closed,

        /// <summary>
        /// The service does not exist or cannot be booked at the moment.
        /// </summary>
        UnknownService,
    }
}
