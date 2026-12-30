namespace CharleysNails.Services.Data.Assistant
{
    using System;

    using Anthropic;
    using Microsoft.Extensions.AI;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;

    /// <summary>
    /// Registers the booking assistant and the AI it uses.
    /// </summary>
    public static class BookingAssistantServiceCollectionExtensions
    {
        /// <summary>
        /// The configuration setting that holds the Anthropic API key.
        /// </summary>
        public const string ApiKeySetting = "Anthropic:ApiKey";

        /// <summary>
        /// The most times the AI may search and read the results before it has to answer.
        /// </summary>
        public const int MaxToolRounds = 5;

        private const string Model = "claude-haiku-5-5";

        /// <summary>
        /// Adds the booking assistant. Without an API key it is still added, but answers that it is not available.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration that may hold the API key.</param>
        /// <returns>The same service collection.</returns>
        public static IServiceCollection AddBookingAssistant(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.TryAddSingleton(TimeProvider.System);
            services.AddTransient<IBookingAssistant, BookingAssistant>();

            var apiKey = configuration[ApiKeySetting];

            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                // Setting the key here also stops the SDK from looking for one in environment variables.
                services.AddChatClient(_ => new AnthropicClient { ApiKey = apiKey.Trim() }.AsIChatClient(Model))
                    .UseLimitedFunctionInvocation();
            }

            return services;
        }

        /// <summary>
        /// Runs the tools the AI asks for, up to <see cref="MaxToolRounds"/> times.
        /// </summary>
        /// <param name="builder">The chat client builder.</param>
        /// <returns>The same builder.</returns>
        public static ChatClientBuilder UseLimitedFunctionInvocation(this ChatClientBuilder builder)
            => builder.UseFunctionInvocation(configure: c => c.MaximumIterationsPerRequest = MaxToolRounds);
    }
}
