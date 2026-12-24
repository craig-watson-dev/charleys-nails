// Web/CharleysNails.Web/Demo/DemoOptions.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;

    using CharleysNails.Data.Seeding;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Configuration.Json;

    /// <summary>
    /// Whether the site is running as a public demo (the <c>DemoMode</c> setting).
    /// </summary>
    public sealed class DemoOptions
    {
        /// <summary>
        /// The message shown when a demo account tries something that is switched off.
        /// </summary>
        public const string BlockedMessage = "This is disabled in the demo.";

        private const string CommittedSettingsFile = "appsettings.json";

        private DemoOptions(bool enabled)
        {
            this.Enabled = enabled;
        }

        /// <summary>
        /// Gets a value indicating whether demo mode is on.
        /// </summary>
        public bool Enabled { get; }

        /// <summary>
        /// Reads the flag and, when it is on, checks the settings a public demo depends on.
        /// </summary>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The demo options.</returns>
        /// <exception cref="InvalidOperationException">A required setting is missing or unsafe.</exception>
        public static DemoOptions FromConfiguration(IConfigurationRoot configuration)
        {
            var options = new DemoOptions(configuration.GetValue<bool>("DemoMode"));
            if (!options.Enabled)
            {
                return options;
            }

            var problems = new List<string>();

            // The committed values are local development defaults, so falling back to them
            // on a server means the real setting is missing.
            if (!IsSetOutsideCommittedFile(configuration, "ConnectionStrings:DefaultConnection"))
            {
                problems.Add("ConnectionStrings__DefaultConnection must be set through an environment variable or app setting.");
            }

            if (!IsSetOutsideCommittedFile(configuration, "AllowedHosts") ||
                configuration["AllowedHosts"]!.Split(';', StringSplitOptions.TrimEntries).Contains("*"))
            {
                problems.Add("AllowedHosts must be set to the site's host name through an environment variable or app setting.");
            }

            var password = configuration["SeedAccounts:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                problems.Add("SeedAccounts__Password must be set.");
            }
            else if (password == configuration["SeedAccounts:AdminPassword"])
            {
                problems.Add("SeedAccounts__AdminPassword must differ from SeedAccounts__Password, which is shown on the login page.");
            }

            if (problems.Count > 0)
            {
                throw new InvalidOperationException("DemoMode is on but not configured safely. " + string.Join(" ", problems));
            }

            return options;
        }

        /// <summary>
        /// Whether this is a shared demo account, which cannot change how it signs in.
        /// </summary>
        /// <param name="user">The signed-in user.</param>
        /// <returns><c>true</c> if the account's sign-in settings are locked.</returns>
        public bool IsLockedAccount(ClaimsPrincipal user)
            => this.Enabled && SeedAccounts.IsDemoAccount(user.Identity?.Name);

        private static bool IsSetOutsideCommittedFile(IConfigurationRoot configuration, string key)
        {
            // Later providers win, so the last one holding the key supplies its value.
            var source = configuration.Providers.LastOrDefault(x => x.TryGet(key, out _));

            return source != null
                && !string.IsNullOrWhiteSpace(configuration[key])
                && !(source is JsonConfigurationProvider json && json.Source.Path == CommittedSettingsFile);
        }
    }
}
