namespace CharleysNails.Services.Data.Tests.Assistant
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;

    using CharleysNails.Data.Seeding;
    using CharleysNails.Services.Data.Assistant;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Data.Tests.Fakes;
    using CharleysNails.Services.Data.Tests.UseInMemoryDatabase;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.AI;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging.Abstractions;
    using Xunit;

    using static CharleysNails.Services.Data.Tests.Fakes.FakeChatClient;

    /// <summary>
    /// Tests the booking assistant with a scripted AI. The services are the seeded ones.
    /// </summary>
    public class BookingAssistantTests : BaseServiceTests
    {
        private const string Monday = "2026-05-25";

        private readonly FakeAvailabilityService availability = new();
        private readonly ManualTimeProvider time = new();

        [Fact]
        public async Task ASearchShouldUseTheRealServiceAndReturnItsSlots()
        {
            var ai = new FakeChatClient(
                Searches(" gel manicure ", Monday, 12, 17, hasNailArt: true, text: "Let me check."),
                Says(" Monday at 2 is open. "));

            var result = await this.AskAsync(ai);

            var search = Assert.Single(this.availability.Searches);
            Assert.Equal(
                new FakeAvailabilityService.Search(await this.GetServiceIdAsync("Gel Manicure"), new DateOnly(2026, 5, 25), 12, 17, 5, true),
                search);

            Assert.False(result.Failed);
            Assert.Equal("Monday at 2 is open.", result.Reply);
            Assert.Equal([FakeAvailabilityService.CreateSlot(search, 14)], result.Slots);
            Assert.True(result.Slots[0].HasNailArt);
        }

        [Fact]
        public async Task SlotsShouldNotComeFromTheText()
        {
            var result = await this.AskAsync(new FakeChatClient(Says("Monday, 25 May 2026 2:00 PM is open.")));

            Assert.False(result.Failed);
            Assert.Empty(result.Slots);
        }

        [Fact]
        public async Task SlotsFromSeveralSearchesShouldBeDistinctAndAtMostFive()
        {
            this.availability.Answer = search => OpenSlotsResult.Found(
                new[] { 10, 11, 12 }.Select(hour => FakeAvailabilityService.CreateSlot(search, hour)).ToList());

            var result = await this.AskAsync(new FakeChatClient(
                Searches("Manicure", Monday),
                Searches("Manicure", Monday),
                Searches("Manicure", "2026-05-26"),
                Says("Here are some times.")));

            Assert.Equal(3, this.availability.Searches.Count);
            Assert.Equal(
                ["2026-05-25 at 10", "2026-05-25 at 11", "2026-05-25 at 12", "2026-05-26 at 10", "2026-05-26 at 11"],
                result.Slots.Select(s => s.Label));
        }

        [Theory]
        [InlineData("Massage", Monday, "The services are: Gel Manicure, Gel Pedicure, Manicure, Pedicure.")]
        [InlineData("Gel", Monday, "no service with that name")]
        [InlineData("Manicure", "next Monday", "yyyy-MM-dd")]
        [InlineData("Manicure", "2026-02-30", "yyyy-MM-dd")]
        public async Task InvalidArgumentsShouldNotBeSearched(string service, string date, string expected)
        {
            var ai = new FakeChatClient(Searches(service, date), Says("Which service would you like?"));

            var result = await this.AskAsync(ai);

            Assert.Empty(this.availability.Searches);
            Assert.Empty(result.Slots);
            Assert.False(result.Failed);
            Assert.Contains(expected, ToolText(ai));
        }

        [Fact]
        public async Task AnUnavailableServiceShouldNotBeSearchedOrListed()
        {
            await this.SeedServicesAsync();
            var id = await this.GetServiceIdAsync("Pedicure");
            await this.ServiceProvider.GetRequiredService<IServicesService>().ChangeAvailabilityAsync(id);
            var ai = new FakeChatClient(Searches("Pedicure", Monday), Says("Sorry."));

            await this.AskAsync(ai);

            Assert.Empty(this.availability.Searches);
            Assert.DoesNotContain("- Pedicure", ai.Requests[0].Options!.Instructions);
        }

        [Theory]
        [InlineData(OpenSlotsError.InvalidHours, "0 to 23")]
        [InlineData(OpenSlotsError.DateInPast, "in the past")]
        [InlineData(OpenSlotsError.DateTooFarAhead, "60 days")]
        [InlineData(OpenSlotsError.Closed, "closed")]
        [InlineData(OpenSlotsError.UnknownService, "cannot be booked")]
        public async Task ARejectedSearchShouldBeExplainedToTheAi(OpenSlotsError error, string expected)
        {
            this.availability.Answer = _ => OpenSlotsResult.Invalid(error);
            var ai = new FakeChatClient(Searches("Manicure", Monday), Says("Sorry."));

            var result = await this.AskAsync(ai);

            Assert.Empty(result.Slots);
            Assert.Contains(expected, ToolText(ai));
        }

        [Fact]
        public async Task ASearchOnAHolidayShouldNameItAndFindTimesOnTheNextOpenDay()
        {
            var canadaDay = new DateOnly(2026, 7, 1);
            this.availability.Answer = search => search.Date == canadaDay
                ? OpenSlotsResult.ClosedForHoliday("Canada Day", canadaDay.AddDays(1))
                : OpenSlotsResult.Found([FakeAvailabilityService.CreateSlot(search, 14)]);
            var ai = new FakeChatClient(Searches("Manicure", "2026-07-01", 12, 17, true), Says("Closed."));

            var result = await this.AskAsync(ai);

            Assert.Contains("closed on Wednesday, 1 July for Canada Day", ToolText(ai));
            Assert.Contains("next open day is Thursday, 2 July", ToolText(ai));
            Assert.Contains("2026-07-02 at 14", ToolText(ai));
            Assert.Equal(this.availability.Searches[0] with { Date = canadaDay.AddDays(1) }, this.availability.Searches[1]);
            Assert.Equal("2026-07-02 at 14", Assert.Single(result.Slots).Label);
        }

        [Fact]
        public async Task TheAiShouldKnowTheComingHolidaysAndTheNextOpenDays()
        {
            var ai = new FakeChatClient(Says("Hello."));

            await this.AskAsync(ai);

            var instructions = ai.Requests[0].Options!.Instructions;
            Assert.Contains("- Canada Day: Wednesday 2026-07-01. Next open day: Thursday 2026-07-02.", instructions);
            Assert.Contains("- Victoria Day: Monday 2027-05-24. Next open day: Tuesday 2027-05-25.", instructions);
        }

        [Fact]
        public async Task TheAiShouldSeeSlotLabelsAndNoRawTimes()
        {
            var ai = new FakeChatClient(Searches("Manicure", Monday), Says("Two o'clock."));
            this.availability.Answer = search => OpenSlotsResult.Found(
                [new OpenSlot(search.ServiceId, "Manicure", new DateTime(2026, 5, 25, 14, 0, 0), "Monday, 25 May 2026 2:00 PM", false)]);

            await this.AskAsync(ai);

            Assert.Contains("Monday, 25 May 2026 2:00 PM", ToolText(ai));
            Assert.DoesNotMatch(new Regex(@"\d{2}:\d{2}:\d{2}|\+00|T\d{2}"), ToolText(ai));
        }

        [Fact]
        public async Task TheRequestShouldHaveOneToolTheLimitsAndTheDateAndServices()
        {
            var ai = new FakeChatClient(Says("Hello."));

            await this.AskAsync(ai, "Any pedicures?");

            var (messages, options) = Assert.Single(ai.Requests);
            Assert.Equal("Any pedicures?", Assert.Single(messages).Text);
            Assert.Equal("find_open_slots", Assert.Single(options!.Tools!).Name);
            Assert.Equal(500, options.MaxOutputTokens);
            Assert.Equal(ReasoningEffort.None, options.Reasoning!.Effort);
            Assert.Contains("Today is Friday, 22 May 2026", options.Instructions);
            Assert.Contains("- Gel Pedicure (90 minutes)", options.Instructions);
            Assert.Contains("phone or email the salon, using the contact details at the bottom of the page", options.Instructions);
            Assert.Contains("end the reply with exactly this sentence: \"Tap a time below to book.\"", options.Instructions);
        }

        [Fact]
        public async Task TheToolShouldSayThatToHourIsExclusiveAndWhenTheEveningEnds()
        {
            var ai = new FakeChatClient(Says("Hello."));

            await this.AskAsync(ai);

            var description = Assert.Single(ai.Requests[0].Options!.Tools!).Description;
            Assert.Contains("toHour is exclusive", description);
            Assert.Contains("\"Between 12 and 4\" means fromHour 12, toHour 16.", description);
            Assert.Contains("toHour 19 from Monday to Friday, 18 on Saturday", description);
        }

        [Fact]
        public async Task EmDashesShouldBeReplacedInTheReply()
        {
            var result = await this.AskAsync(new FakeChatClient(Says("Friday, 29 May is open \u2014 at 2:00 PM\u2014or later.")));

            Assert.Equal("Friday, 29 May is open, at 2:00 PM, or later.", result.Reply);
        }

        [Theory]
        [InlineData("The customer is unclear, so I need to ask.\n\n<reply>\nWhich service?\n</reply>")]
        [InlineData("The customer is unclear. <reply>Which service?")]
        public async Task OnlyTheTextInTheReplyTagsShouldBeShown(string text)
        {
            var result = await this.AskAsync(new FakeChatClient(Says(text)));

            Assert.Equal("Which service?", result.Reply);
        }

        [Fact]
        public async Task TheToolShouldOnlyOfferTheActiveServices()
        {
            await this.SeedServicesAsync();
            var id = await this.GetServiceIdAsync("Pedicure");
            await this.ServiceProvider.GetRequiredService<IServicesService>().ChangeAvailabilityAsync(id);
            var ai = new FakeChatClient(Says("Hello."));

            await this.AskAsync(ai);

            var tool = Assert.IsAssignableFrom<AIFunction>(Assert.Single(ai.Requests[0].Options!.Tools!));
            var choices = tool.JsonSchema.GetProperty("properties").GetProperty("service").GetProperty("enum");

            Assert.Equal(["Gel Manicure", "Gel Pedicure", "Manicure"], choices.EnumerateArray().Select(x => x.GetString()));
            Assert.Equal(true, tool.AdditionalProperties["Strict"]);
        }

        [Fact]
        public async Task ToolRoundsShouldStopAtFive()
        {
            var searches = Enumerable.Range(0, 5).Select(_ => Searches("Manicure", Monday));
            var ai = new FakeChatClient([.. searches, Says("That is all I found.")]);

            var result = await this.AskAsync(ai);

            Assert.False(result.Failed);
            Assert.Equal(5, this.availability.Searches.Count);
            Assert.Equal(6, ai.Requests.Count);
            Assert.Null(ai.Requests[5].Options!.Tools);
        }

        [Theory]
        [InlineData(300, false)]
        [InlineData(301, true)]
        public async Task AMessageOver300CharactersShouldNotReachTheAi(int length, bool rejected)
        {
            var ai = new FakeChatClient(Says("Hello."));

            var result = await this.AskAsync(ai, new string('a', length));

            Assert.Equal(rejected, result.Failed);
            Assert.Equal(rejected ? 0 : 1, ai.Requests.Count);
        }

        [Fact]
        public async Task ABlankMessageShouldNotReachTheAi()
        {
            var ai = new FakeChatClient(Says("Hello."));

            Assert.True((await this.AskAsync(ai, "  ")).Failed);
            Assert.Empty(ai.Requests);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ASlowAnswerShouldFailAfter20Seconds(bool stopsWhenCancelled)
        {
            var never = new TaskCompletionSource<ChatResponse>();
            var ai = new FakeChatClient(
                Searches("Manicure", Monday),
                token => stopsWhenCancelled ? never.Task.WaitAsync(token) : never.Task);

            var asking = this.AskAsync(ai);
            await WaitUntilAsync(() => ai.Requests.Count == 2);

            Assert.Equal(TimeSpan.FromSeconds(20), this.time.DueTime);
            Assert.False(asking.IsCompleted);

            this.time.Fire();
            var result = await asking.WaitAsync(TimeSpan.FromSeconds(10));

            Assert.True(result.Failed);
            Assert.Empty(result.Slots);
        }

        [Fact]
        public async Task ACancelledRequestShouldStopWithoutAResult()
        {
            using var cancel = new CancellationTokenSource();
            var ai = new FakeChatClient(token =>
            {
                cancel.Cancel();
                return Task.FromCanceled<ChatResponse>(token);
            });

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => this.AskAsync(ai, cancellationToken: cancel.Token));
        }

        [Fact]
        public async Task AnApiErrorOrEmptyReplyShouldFail()
        {
            var error = await this.AskAsync(new FakeChatClient(_ => throw new InvalidOperationException("secret detail")));
            var empty = await this.AskAsync(new FakeChatClient(Says(string.Empty, ChatFinishReason.Length)));

            Assert.Equal(BookingAssistantResult.Failure(BookingAssistant.NotAvailableReply).Reply, error.Reply);
            Assert.True(error.Failed);
            Assert.True(empty.Failed);
        }

        [Fact]
        public async Task AMessageTheAiRefusesShouldBeDeclined()
        {
            var result = await this.AskAsync(new FakeChatClient(Says("Partial", ChatFinishReason.ContentFilter)));

            Assert.False(result.Failed);
            Assert.Equal(BookingAssistant.DeclinedReply, result.Reply);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task WithoutAnApiKeyTheAssistantShouldNotBeAvailable(string? key)
        {
            await using var provider = this.BuildRegisteredServices(key);

            Assert.Null(provider.GetService<IChatClient>());

            var result = await provider.GetRequiredService<IBookingAssistant>().AskAsync("Any manicures on Monday?");

            Assert.True(result.Failed);
            Assert.Equal(BookingAssistant.NotAvailableReply, result.Reply);
        }

        [Fact]
        public async Task WithAnApiKeyTheRightModelAndLimitShouldBeRegistered()
        {
            await using var provider = this.BuildRegisteredServices("not-a-real-key");

            var client = provider.GetRequiredService<IChatClient>();

            Assert.Equal("claude-haiku-5-5", client.GetService<ChatClientMetadata>()!.DefaultModelId);
            Assert.Equal(5, client.GetService<FunctionInvokingChatClient>()!.MaximumIterationsPerRequest);
            Assert.NotNull(provider.GetRequiredService<IBookingAssistant>());
        }

        private static string ToolText(FakeChatClient ai)
            => ai.Requests[^1].Messages
                .SelectMany(m => m.Contents)
                .OfType<FunctionResultContent>()
                .Single()
                .Result!
                .ToString()!;

        private static async Task WaitUntilAsync(Func<bool> condition)
        {
            for (var i = 0; i < 500 && !condition(); i++)
            {
                await Task.Delay(10);
            }

            Assert.True(condition());
        }

        private ServiceProvider BuildRegisteredServices(string? key)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Anthropic:ApiKey"] = key })
                .Build();

            return new ServiceCollection()
                .AddLogging()
                .AddSingleton<IAvailabilityService>(this.availability)
                .AddSingleton(this.ServiceProvider.GetRequiredService<IServicesService>())
                .AddSingleton(this.ServiceProvider.GetRequiredService<ISystemClock>())
                .AddBookingAssistant(configuration)
                .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
        }

        private async Task<BookingAssistantResult> AskAsync(
            FakeChatClient ai,
            string message = "Do you have a time on Monday?",
            CancellationToken cancellationToken = default)
        {
            await this.SeedServicesAsync();

            var assistant = new BookingAssistant(
                this.availability,
                this.ServiceProvider.GetRequiredService<IServicesService>(),
                this.ServiceProvider.GetRequiredService<ISystemClock>(),
                this.time,
                NullLogger<BookingAssistant>.Instance,
                ai.AsBuilder().UseLimitedFunctionInvocation().Build());

            return await assistant.AskAsync(message, cancellationToken);
        }

        // Does nothing if the services are already there.
        private async Task SeedServicesAsync()
        {
            await new ServicesSeeder().SeedAsync(this.DbContext, this.ServiceProvider);
            await this.DbContext.SaveChangesAsync();
        }

        private Task<int> GetServiceIdAsync(string name)
            => this.DbContext.Services.Where(s => s.Name == name).Select(s => s.Id).SingleAsync();
    }
}
