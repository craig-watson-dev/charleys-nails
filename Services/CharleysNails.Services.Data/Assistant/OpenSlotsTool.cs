namespace CharleysNails.Services.Data.Assistant
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Web.ViewModels.SalonServices;
    using Microsoft.Extensions.AI;

    /// <summary>
    /// The only tool the AI has. It turns the AI's arguments into a search for open slots, and keeps
    /// the slots found. Use a new one for each message.
    /// </summary>
    internal sealed class OpenSlotsTool
    {
        /// <summary>
        /// The name the AI calls the tool by.
        /// </summary>
        public const string Name = "find_open_slots";

        /// <summary>
        /// The most slots to keep for one message.
        /// </summary>
        public const int MaxSlots = 5;

        private readonly IAvailabilityService availabilityService;
        private readonly IReadOnlyList<StaffServiceViewModel> services;
        private readonly List<OpenSlot> slots = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenSlotsTool"/> class.
        /// </summary>
        /// <param name="availabilityService">The service that runs the searches.</param>
        /// <param name="services">The services that can be booked.</param>
        public OpenSlotsTool(
            IAvailabilityService availabilityService,
            IReadOnlyList<StaffServiceViewModel> services)
        {
            this.availabilityService = availabilityService;
            this.services = services;
        }

        /// <summary>
        /// Gets the slots found so far, in the order they were found.
        /// </summary>
        public IReadOnlyList<OpenSlot> Slots => this.slots;

        /// <summary>
        /// Describes the tool to the AI.
        /// </summary>
        /// <returns>The function the AI can call.</returns>
        public AIFunction ToFunction()
            => new ServiceChoiceFunction(
                AIFunctionFactory.Create(
                    this.FindOpenSlotsAsync,
                    new AIFunctionFactoryOptions
                    {
                        Name = Name,
                        Description = BuildDescription(),

                        // Makes the API enforce the schema. Without it, the service names are only a hint.
                        AdditionalProperties = new Dictionary<string, object?> { ["Strict"] = true },
                    }),
                this.services.Select(s => s.Name));

        private static string BuildDescription()
            => $"""
                Finds open appointment start times for one service on one day. It only searches; it does not book.
                Hours use the 24-hour clock. toHour is exclusive: start times are at or after fromHour and before toHour, never at toHour. "Between 12 and 4" means fromHour 12, toHour 16.
                Morning is fromHour 10, toHour 12. Afternoon is fromHour 12, toHour 17. Evening is fromHour 17 to closing: toHour {GlobalConstants.AppointmentSettings.WeekdayClosingHour} from Monday to Friday, {GlobalConstants.AppointmentSettings.SaturdayClosingHour} on Saturday.
                """;

        private static string Describe(OpenSlotsError error)
            => error switch
            {
                OpenSlotsError.InvalidHours =>
                    "Not searched: the hours must be from 0 to 23, and fromHour must be before toHour.",
                OpenSlotsError.DateInPast => "Not searched: that date is in the past.",
                OpenSlotsError.DateTooFarAhead =>
                    $"Not searched: only the next {GlobalConstants.AppointmentSettings.MaxSearchDaysAhead} days can be searched.",
                OpenSlotsError.Closed => "The salon is closed that day.",
                OpenSlotsError.UnknownService => "Not searched: that service cannot be booked at the moment.",
                _ => "Not searched.",
            };

        private static string FormatDay(DateOnly day)
            => day.ToString("dddd, d MMMM", CultureInfo.InvariantCulture);

        private async Task<string> FindOpenSlotsAsync(
            [Description("The service the customer wants.")] string service,
            [Description("The date in Pacific time, as yyyy-MM-dd.")] string date,
            [Description("The earliest start hour, 0 to 23. Use 0 if the customer gave no time.")] int fromHour,
            [Description("The exclusive end hour, 0 to 23. Start times are before it, never at it, so for \"until 4\" use 16, not 17. Use 23 if the customer gave no time.")] int toHour,
            [Description("Whether the customer wants nail art, which takes longer.")] bool hasNailArt = false)
        {
            var match = this.services.FirstOrDefault(
                s => string.Equals(s.Name.Trim(), service?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                return "Not searched: there is no service with that name. The services are: " +
                    string.Join(", ", this.services.Select(s => s.Name)) + ".";
            }

            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
            {
                return "Not searched: the date must be a real date written as yyyy-MM-dd.";
            }

            var result = await SearchAsync(day);

            if (result.Holiday is not { } holiday)
            {
                return this.Report(match.Name, result);
            }

            // The customer cannot answer "yes" to an offer, because each message starts afresh, so the
            // next open day is searched straight away.
            var nextResult = await SearchAsync(holiday.NextOpenDay);

            return $"The salon is closed on {FormatDay(day)} for {holiday.Name}. " +
                $"The next open day is {FormatDay(holiday.NextOpenDay)}, which was searched instead. " +
                this.Report(match.Name, nextResult);

            Task<OpenSlotsResult> SearchAsync(DateOnly searchDay)
                => this.availabilityService.FindOpenSlotsAsync(
                    match.ServiceId,
                    searchDay,
                    fromHour,
                    toHour,
                    MaxSlots,
                    hasNailArt);
        }

        /// <summary>
        /// Keeps the slots a search found, and puts its result in words for the AI.
        /// </summary>
        private string Report(string serviceName, OpenSlotsResult result)
        {
            if (result.Error is { } error)
            {
                return Describe(error);
            }

            if (result.Slots.Count == 0)
            {
                return $"No open times for {serviceName} on that day between those hours.";
            }

            // The AI may repeat a search, so the same slot can be found twice.
            this.slots.AddRange(result.Slots.Except(this.slots).Take(MaxSlots - this.slots.Count).ToList());

            return $"Open start times for {serviceName}, Pacific time, earliest first (at most {MaxSlots} are listed): " +
                string.Join("; ", result.Slots.Select(s => s.Label)) + ".";
        }

        /// <summary>
        /// Lists the service names in the tool's schema, which an attribute cannot do because they come
        /// from the database.
        /// </summary>
        private sealed class ServiceChoiceFunction : DelegatingAIFunction
        {
            public ServiceChoiceFunction(AIFunction function, IEnumerable<string> serviceNames)
                : base(function)
            {
                var names = serviceNames.Distinct().Select(name => (JsonNode?)name).ToArray();
                var schema = JsonNode.Parse(function.JsonSchema.GetRawText())!;

                // An empty list of choices is not a valid schema.
                if (names.Length > 0)
                {
                    schema["properties"]!["service"]!["enum"] = new JsonArray(names);
                }

                this.JsonSchema = JsonSerializer.SerializeToElement(schema);
            }

            public override JsonElement JsonSchema { get; }
        }
    }
}
