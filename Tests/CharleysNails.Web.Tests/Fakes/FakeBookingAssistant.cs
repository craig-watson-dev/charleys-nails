namespace CharleysNails.Web.Tests.Fakes
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Assistant;

    /// <summary>
    /// Gives one chosen answer, and records what it was asked.
    /// </summary>
    public sealed class FakeBookingAssistant : IBookingAssistant
    {
        private readonly Func<BookingAssistantResult> answer;

        public FakeBookingAssistant(Func<BookingAssistantResult> answer)
        {
            this.answer = answer;
        }

        public List<string> Messages { get; } = [];

        public Task<BookingAssistantResult> AskAsync(string message, CancellationToken cancellationToken = default)
        {
            this.Messages.Add(message);
            return Task.FromResult(this.answer());
        }
    }
}
