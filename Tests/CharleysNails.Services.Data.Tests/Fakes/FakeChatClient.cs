namespace CharleysNails.Services.Data.Tests.Fakes
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.AI;

    /// <summary>
    /// Stands in for the AI: gives the scripted responses in order, then repeats the last one.
    /// </summary>
    public sealed class FakeChatClient : IChatClient
    {
        private readonly Func<CancellationToken, Task<ChatResponse>>[] script;

        public FakeChatClient(params Func<CancellationToken, Task<ChatResponse>>[] script)
        {
            this.script = script;
        }

        /// <summary>
        /// Gets the messages and options of each request, as they were when it was sent.
        /// </summary>
        public List<(List<ChatMessage> Messages, ChatOptions? Options)> Requests { get; } = [];

        public static Func<CancellationToken, Task<ChatResponse>> Says(string text, ChatFinishReason? reason = null)
            => _ => Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, text))
            {
                FinishReason = reason ?? ChatFinishReason.Stop,
            });

        public static Func<CancellationToken, Task<ChatResponse>> Searches(
            string service,
            string date,
            int fromHour = 0,
            int toHour = 23,
            bool? hasNailArt = null,
            string text = "")
        {
            var arguments = new Dictionary<string, object?>
            {
                ["service"] = service,
                ["date"] = date,
                ["fromHour"] = fromHour,
                ["toHour"] = toHour,
            };

            if (hasNailArt != null)
            {
                arguments["hasNailArt"] = hasNailArt;
            }

            return _ => Task.FromResult(new ChatResponse(new ChatMessage(
                ChatRole.Assistant,
                [new TextContent(text), new FunctionCallContent(Guid.NewGuid().ToString(), "find_open_slots", arguments)]))
            {
                FinishReason = ChatFinishReason.ToolCalls,
            });
        }

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            this.Requests.Add((messages.ToList(), options));

            return this.script[Math.Min(this.Requests.Count, this.script.Length) - 1](cancellationToken);
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose()
        {
        }
    }
}
