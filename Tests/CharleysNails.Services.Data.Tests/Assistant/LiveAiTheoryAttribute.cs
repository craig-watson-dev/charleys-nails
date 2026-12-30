namespace CharleysNails.Services.Data.Tests.Assistant
{
    using System;

    using CharleysNails.Services.Data.Assistant;
    using Microsoft.Extensions.Configuration;
    using Xunit;

    /// <summary>
    /// A theory that calls the real Anthropic API. It is skipped if there is no API key.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class LiveAiTheoryAttribute : TheoryAttribute
    {
        // The web project's user-secrets, so the tests use the same key as the app.
        private const string WebUserSecretsId = "aspnet-CharleysNails-BBB373B5-EF3F-4DBB-B8AA-7152CEC275BF";

        public LiveAiTheoryAttribute()
        {
            if (string.IsNullOrWhiteSpace(Configuration[BookingAssistantServiceCollectionExtensions.ApiKeySetting]))
            {
                this.Skip = "Needs an Anthropic:ApiKey in the web project's user-secrets.";
            }
        }

        public static IConfiguration Configuration { get; } =
            new ConfigurationBuilder().AddUserSecrets(WebUserSecretsId).Build();
    }
}
