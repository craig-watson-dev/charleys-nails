namespace CharleysNails.Services.Data.Assistant
{
    using System.Collections.Generic;

    using CharleysNails.Services.Data.Availability;

    /// <summary>
    /// The booking assistant's answer.
    /// </summary>
    /// <param name="Reply">The reply as plain text. It is not HTML, so encode it before showing it.</param>
    /// <param name="Slots">The open times the searches found. They never come from the AI's text.</param>
    /// <param name="Failed">Whether the message could not be answered. The reply then says why.</param>
    public sealed record BookingAssistantResult(string Reply, IReadOnlyList<OpenSlot> Slots, bool Failed)
    {
        /// <summary>
        /// Creates a result for a message that could not be answered.
        /// </summary>
        /// <param name="reply">What to tell the customer.</param>
        /// <returns>The result.</returns>
        public static BookingAssistantResult Failure(string reply) => new(reply, [], true);
    }
}
