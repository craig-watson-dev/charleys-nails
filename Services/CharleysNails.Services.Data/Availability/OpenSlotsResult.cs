namespace CharleysNails.Services.Data.Availability
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The result of a search for open slots: either the slots, which may be none, or an error.
    /// </summary>
    public sealed class OpenSlotsResult
    {
        private OpenSlotsResult(IReadOnlyList<OpenSlot> slots, OpenSlotsError? error)
        {
            this.Slots = slots;
            this.Error = error;
        }

        /// <summary>
        /// Gets the slots found, earliest first. Empty if there is an error.
        /// </summary>
        public IReadOnlyList<OpenSlot> Slots { get; }

        /// <summary>
        /// Gets the reason the search was not run, or null if it was.
        /// </summary>
        public OpenSlotsError? Error { get; }

        /// <summary>
        /// Gets the statutory holiday that the salon is closed for and the next day it is open, or null if
        /// the date is not a holiday.
        /// </summary>
        public (string Name, DateOnly NextOpenDay)? Holiday { get; private init; }

        /// <summary>
        /// Creates the result of a search that was run.
        /// </summary>
        /// <param name="slots">The slots found.</param>
        /// <returns>The result.</returns>
        public static OpenSlotsResult Found(IReadOnlyList<OpenSlot> slots) => new(slots, null);

        /// <summary>
        /// Creates the result of a search that was not run.
        /// </summary>
        /// <param name="error">The reason.</param>
        /// <returns>The result.</returns>
        public static OpenSlotsResult Invalid(OpenSlotsError error) => new([], error);

        /// <summary>
        /// Creates the result of a search on a statutory holiday.
        /// </summary>
        /// <param name="name">The holiday's name.</param>
        /// <param name="nextOpenDay">The next day the salon is open.</param>
        /// <returns>The result.</returns>
        public static OpenSlotsResult ClosedForHoliday(string name, DateOnly nextOpenDay)
            => new([], OpenSlotsError.Closed) { Holiday = (name, nextOpenDay) };
    }
}
