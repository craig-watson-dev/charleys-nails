// Tests/CharleysNails.Web.Tests/Integration/DemoWakingTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Sockets;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Configurations;
    using CharleysNails.Web.Demo;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.DependencyInjection.Extensions;
    using Microsoft.Extensions.Logging.Abstractions;
    using Xunit;

    /// <summary>
    /// Visitors who arrive while the demo's database is paused get a page that reloads itself,
    /// not a long wait or an error.
    /// </summary>
    public class DemoWakingTests
    {
        private const string Message = "The demo is waking up.<br />This takes about a minute.";
        private const string LoginUrl = "/Identity/Account/Login";

        [Fact]
        public async Task AFirstVisitWhilePausedShouldGetThePageThenTheAddressAskedFor()
        {
            const string Url = LoginUrl + "?ReturnUrl=%2FAppointments";
            var probe = new FakeProbe { IsAwake = false };
            using var root = new DemoWebApplicationFactory { WaitForStartup = false };
            using var factory = WithProbe(root, probe);
            var client = factory.CreateClient();

            foreach (var url in new[] { "/", Url, "/no-such-page" })
            {
                await AssertWakingAsync(await client.GetAsync(url));
            }

            probe.IsAwake = true;
            var response = await RetryWhileWakingAsync(() => client.GetAsync(Url));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(Url, response.RequestMessage!.RequestUri!.PathAndQuery);
            Assert.Contains("Input.Password", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            Assert.False(response.Headers.Contains("Refresh"));
        }

        // The app is still running, but the database paused after its last visitor.
        [Fact]
        public async Task ADatabaseThatPausesLaterShouldGetThePageAndKeepSubmittedForms()
        {
            var probe = new FakeProbe();
            using var root = new DemoWebApplicationFactory();
            using var factory = WithProbe(root, probe);
            var client = factory.CreateClient();
            var form = await client.GetStringAsync(LoginUrl);
            Assert.DoesNotContain(Message, form, StringComparison.Ordinal);

            probe.IsAwake = false;
            factory.Services.GetRequiredService<DemoDatabase>().Distrust();
            await AssertWakingAsync(await client.GetAsync("/"));

            // A form sent now waits for the database and is then handled.
            var token = Regex.Match(form, "__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            var signIn = client.PostAsync(LoginUrl, new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Input.Email"] = "casey.customer@example.com",
                ["Input.Password"] = TestWebApplicationFactory.SeedPassword,
                ["__RequestVerificationToken"] = token,
            }));
            await Task.Delay(TimeSpan.FromSeconds(3));
            Assert.False(signIn.IsCompleted);

            probe.IsAwake = true;
            var response = await signIn;
            Assert.Equal((HttpStatusCode.OK, "/"), (response.StatusCode, response.RequestMessage!.RequestUri!.AbsolutePath));
            Assert.Contains("Hello Casey", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task APageThatFailsBecauseTheDatabaseStoppedShouldGetTheWakingPageNotTheErrorPage()
        {
            var probe = new FakeProbe();
            var database = new StoppingDatabase(probe);
            using var root = new DemoWebApplicationFactory();
            using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDatabaseProbe>();
                services.AddSingleton<IDatabaseProbe>(probe);
                services.ConfigureDbContext<ApplicationDbContext>(options => options.AddInterceptors(database));
            }));
            var client = await factory.SignInAsync("manager@example.com", TestWebApplicationFactory.SeedPassword);

            database.IsStopping = true;

            await AssertWakingAsync(await client.GetAsync("/Identity/Account/Manage"));
        }

        // The real check, against a server that refuses logins as Azure SQL does. Only a paused
        // database is worth waiting for. Startup creates a missing one (4060), and a wrong password
        // (18456) must reach the logs as an error.
        [Theory]
        [InlineData(40613, false)]
        [InlineData(4060, true)]
        [InlineData(18456, true)]
        public async Task OnlyAPausedDatabaseShouldCountAsAsleep(int loginError, bool isAwake)
        {
            using var server = new UnavailableSqlServer(loginError);
            using var provider = new ServiceCollection()
                .AddApplicationDbContext(server.ConnectionString)
                .BuildServiceProvider();
            var probe = new SqlServerProbe(provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<SqlServerProbe>.Instance);

            Assert.Equal(isAwake, await probe.IsAwakeAsync());
        }

        // A resuming database can also accept the connection and not answer the login in time.
        // EF Core does not retry that, so without this check the visitor gets the error page.
        [Fact]
        public async Task ALoginThatTimesOutShouldCountAsAsleep()
        {
            using var server = new TcpListener(IPAddress.Loopback, 0);
            server.Start();
            var port = ((IPEndPoint)server.LocalEndpoint).Port;
            using var provider = new ServiceCollection()
                .AddApplicationDbContext($"Server=tcp:127.0.0.1,{port};Database=demo;User Id=test;Password=test;Encrypt=False;Connect Timeout=2")
                .BuildServiceProvider();
            var probe = new SqlServerProbe(provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<SqlServerProbe>.Instance);

            Assert.False(await probe.IsAwakeAsync());
        }

        private static WebApplicationFactory<Program> WithProbe(DemoWebApplicationFactory root, IDatabaseProbe probe)
            => root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDatabaseProbe>();
                services.AddSingleton(probe);
            }));

        private static async Task AssertWakingAsync(HttpResponseMessage response)
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
            Assert.Contains(Message, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            Assert.Equal("10", response.Headers.GetValues("Refresh").Single());
            Assert.True(response.Headers.CacheControl!.NoStore);
        }

        // What the page's reload does, without the ten-second waits.
        private static async Task<HttpResponseMessage> RetryWhileWakingAsync(Func<Task<HttpResponseMessage>> send)
        {
            for (var i = 0; i < 20; i++)
            {
                var response = await send();
                if (response.StatusCode != HttpStatusCode.ServiceUnavailable)
                {
                    return response;
                }
            }

            throw new TimeoutException("The site never woke up.");
        }

        private sealed class FakeProbe : IDatabaseProbe
        {
            public bool IsAwake { get; set; } = true;

            public Task<bool> IsAwakeAsync() => Task.FromResult(this.IsAwake);
        }

        private sealed class StoppingDatabase(FakeProbe probe) : IMaterializationInterceptor
        {
            public bool IsStopping { get; set; }

            public InterceptionResult<object> CreatingInstance(
                MaterializationInterceptionData materializationData,
                InterceptionResult<object> result)
            {
                if (!this.IsStopping)
                {
                    return result;
                }

                probe.IsAwake = false;
                throw new InvalidOperationException("Simulated database failure");
            }
        }
    }
}
