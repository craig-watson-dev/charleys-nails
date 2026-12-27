// Tests/CharleysNails.Web.Tests/Integration/DemoDailyResetTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Demo;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Xunit;

    /// <summary>
    /// The daily reset of a demo that keeps running, and the health check that keeps it running.
    /// </summary>
    public class DemoDailyResetTests
    {
        private const string VisitorsName = "Changed by a visitor";
        private const string WakingMessage = "The demo is waking up";

        private readonly AdjustableTime time = new();
        private readonly SaveHook saves = new();

        [Fact]
        public async Task TheFirstRequestAfterADayShouldResetInTheBackgroundBehindTheWakingPage()
        {
            using var root = new DemoWebApplicationFactory();
            using var factory = this.Configure(root);
            var client = factory.CreateClient();
            await ChangeSalonAsync(factory);
            var finishReset = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            this.saves.BeforeSave = () => finishReset.Task;
            this.time.Offset = TimeSpan.FromHours(25);

            foreach (var url in new[] { "/", "/Identity/Account/Login" })
            {
                var waking = await client.GetAsync(url);
                Assert.Equal(HttpStatusCode.ServiceUnavailable, waking.StatusCode);
                Assert.Contains(WakingMessage, await waking.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            }

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/healthz")).StatusCode);

            finishReset.SetResult();
            await WaitUntilPreparedAsync(factory);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
            Assert.NotEqual(VisitorsName, await GetSalonNameAsync(factory));

            // The next day counts from this reset.
            await ChangeSalonAsync(factory);
            this.time.Offset = TimeSpan.FromHours(48);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
            Assert.Equal(VisitorsName, await GetSalonNameAsync(factory));

            this.time.Offset = TimeSpan.FromHours(50);
            await client.GetAsync("/");
            await WaitUntilPreparedAsync(factory);
            Assert.NotEqual(VisitorsName, await GetSalonNameAsync(factory));
        }

        [Fact]
        public async Task AFailedResetShouldBeTriedAgainWithoutStoppingTheApp()
        {
            using var root = new DemoWebApplicationFactory();
            using var factory = this.Configure(root);
            var client = factory.CreateClient();
            await ChangeSalonAsync(factory);
            var failures = 0;
            this.saves.BeforeSave = () => Interlocked.Increment(ref failures) == 1
                ? throw new InvalidOperationException("Simulated reset failure")
                : Task.CompletedTask;
            this.time.Offset = TimeSpan.FromHours(25);

            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/")).StatusCode);
            await WaitUntilPreparedAsync(factory);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
            Assert.NotEqual(VisitorsName, await GetSalonNameAsync(factory));
        }

        // Otherwise the uptime monitor would wake the database every day for nobody.
        [Fact]
        public async Task TheHealthCheckShouldNotStartADueReset()
        {
            using var root = new DemoWebApplicationFactory();
            using var factory = this.Configure(root);
            var client = factory.CreateClient();
            await ChangeSalonAsync(factory);
            this.time.Offset = TimeSpan.FromHours(25);

            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/healthz")).StatusCode);

            Assert.True(factory.Services.GetRequiredService<DemoDatabase>().IsPrepared);
            Assert.Equal(VisitorsName, await GetSalonNameAsync(factory));
        }

        // Uptime monitors often send HEAD.
        [Theory]
        [InlineData("GET")]
        [InlineData("HEAD")]
        public async Task TheHealthCheckShouldAnswerWhileTheDatabaseIsPaused(string method)
        {
            var probe = new PausedProbe();
            using var root = new DemoWebApplicationFactory { WaitForStartup = false };
            using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDatabaseProbe>();
                services.AddSingleton<IDatabaseProbe>(probe);
            }));
            var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            using var request = new HttpRequestMessage(new HttpMethod(method), "/healthz");
            var response = await client.SendAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        }

        private static async Task ChangeSalonAsync(WebApplicationFactory<Program> factory)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            (await db.Salons.SingleAsync()).Name = VisitorsName;
            await db.SaveChangesAsync();
        }

        private static async Task<string> GetSalonNameAsync(WebApplicationFactory<Program> factory)
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await db.Salons.Select(x => x.Name).SingleAsync();
        }

        private static async Task WaitUntilPreparedAsync(WebApplicationFactory<Program> factory)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var database = factory.Services.GetRequiredService<DemoDatabase>();
            while (!database.IsPrepared)
            {
                await Task.Delay(50, timeout.Token);
            }
        }

        private WebApplicationFactory<Program> Configure(DemoWebApplicationFactory root)
            => root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(this.time);
                services.ConfigureDbContext<ApplicationDbContext>(options => options.AddInterceptors(this.saves));
            }));

        private sealed class AdjustableTime : TimeProvider
        {
            public TimeSpan Offset { get; set; }

            public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + this.Offset;
        }

        private sealed class PausedProbe : IDatabaseProbe
        {
            public Task<bool> IsAwakeAsync() => Task.FromResult(false);
        }

        private sealed class SaveHook : SaveChangesInterceptor
        {
            public Func<Task> BeforeSave { get; set; } = () => Task.CompletedTask;

            public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
                DbContextEventData eventData,
                InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
            {
                await this.BeforeSave();
                return result;
            }
        }
    }
}
