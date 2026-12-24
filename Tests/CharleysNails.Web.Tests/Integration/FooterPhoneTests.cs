// Tests/CharleysNails.Web.Tests/Integration/FooterPhoneTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Net;
    using System.Reflection;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.TestHost;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The footer shows the salon's own phone number, not a separate hard-coded one.
    /// </summary>
    public class FooterPhoneTests
    {
        [Fact]
        public async Task FooterShouldShowTheSeededSalonPhone()
        {
            using var factory = new TestWebApplicationFactory("Staging");

            var body = await factory.CreateClient().GetStringAsync("/Home/Privacy");

            Assert.Contains("href=\"tel:6045550100\"", body);
            Assert.Contains("604-555-0100", body);
        }

        [Fact]
        public async Task FooterShouldFollowAChangedSalonPhone()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var client = factory.CreateClient();

            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await db.Salons.SingleAsync()).Phone = "604-555-0142";
                await db.SaveChangesAsync();
            }

            var body = await client.GetStringAsync("/Home/Privacy");

            Assert.Contains("href=\"tel:6045550142\"", body);
            Assert.DoesNotContain("604-555-0100", body);
        }

        [Fact]
        public async Task ErrorPageShouldStillRenderWhenTheDatabaseFails()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            using var broken = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(x =>
            {
                x.AddSingleton(DispatchProxy.Create<IServicesService, FailingService>());
                x.AddSingleton(DispatchProxy.Create<ISalonsService, FailingService>());
            }));

            var response = await broken.CreateClient().GetAsync("/");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Contains("An error occurred while processing your request.", body);
        }

        /// <summary>
        /// Stands in for a service whose database is unavailable: every call throws.
        /// </summary>
        public class FailingService : DispatchProxy
        {
            protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
                => throw new InvalidOperationException("Database down");
        }
    }
}
