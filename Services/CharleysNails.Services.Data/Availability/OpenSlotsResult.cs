namespace CharleysNails.Services.Data.Availability
{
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
    }
}
