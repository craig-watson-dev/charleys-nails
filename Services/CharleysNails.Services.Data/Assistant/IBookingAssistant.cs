namespace CharleysNails.Services.Data.Assistant
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Answers a customer's question about open appointment times.
    /// It can only search: it cannot book, change or cancel anything, or read customer data.
    /// </summary>
    public interface IBookingAssistant
    {
        /// <summary>
        /// Answers one message. Earlier messages are not remembered.
        /// </summary>
        /// <param name="message">The customer's message.</param>
        /// <param name="cancellationToken">Cancels the request, such as when the visitor leaves.</param>
        /// <returns>The answer. A problem is reported as a failed result, not an exception.</returns>
        Task<BookingAssistantResult> AskAsync(string message, CancellationToken cancellationToken = default);
    }
}
