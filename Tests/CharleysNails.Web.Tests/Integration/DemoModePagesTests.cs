// Tests/CharleysNails.Web.Tests/Integration/DemoModePagesTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Messaging;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity.UI.Services;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// What visitors see in demo mode: banner, login panel, no sign-up, and the email outbox.
    /// </summary>
    public class DemoModePagesTests
    {
        private const string BannerText = "This is a demo site. Data resets daily. No real bookings or emails.";
        private const string LoginUrl = "/Identity/Account/Login";
        private const string OutboxUrl = "/DemoOutbox";
        private const string CustomerEmail = "casey.customer@example.com";

        [Theory]
        [InlineData("/")]
        [InlineData("/Services")]
        [InlineData(LoginUrl)]
        [InlineData("/no-such-page")]
        public async Task EveryPageShouldShowTheBannerInDemoMode(string url)
        {
            using var factory = new DemoWebApplicationFactory();
            var response = await factory.CreateClient().GetAsync(url);
            var body = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Contains(BannerText, body, StringComparison.Ordinal);
            Assert.Contains("href=\"/DemoOutbox\"", body, StringComparison.Ordinal);
        }

        [Fact]
        public async Task NothingShouldChangeOutsideDemoMode()
        {
            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient();

            Assert.DoesNotContain("demo-banner", await client.GetStringAsync("/"), StringComparison.Ordinal);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(OutboxUrl)).StatusCode);
            Assert.Contains("Input.FirstName", await client.GetStringAsync("/Identity/Account/Register"), StringComparison.Ordinal);
            Assert.Contains("/Identity/Account/Register", await client.GetStringAsync(LoginUrl), StringComparison.Ordinal);
        }

        [Fact]
        public async Task LoginPanelShouldOfferTheDemoAccountsButNotTheOwners()
        {
            using var factory = new DemoWebApplicationFactory();
            var body = await factory.CreateClient().GetStringAsync(LoginUrl);

            var offered = Regex.Matches(body, "<a href=\"#\" class=\"dev-login[^>]*data-email=\"([^\"]+)\"")
                .Select(x => x.Groups[1].Value);

            Assert.Equal(SeedAccounts.Demo.Select(x => x.Email), offered);
            Assert.Contains(SeedAccounts.DemoAdminEmail, body, StringComparison.Ordinal);
            Assert.DoesNotContain("\"" + SeedAccounts.AdminEmail, body, StringComparison.Ordinal);
            Assert.DoesNotContain(">" + SeedAccounts.AdminEmail, body, StringComparison.Ordinal);
            Assert.DoesNotContain(DemoWebApplicationFactory.AdminPassword, body, StringComparison.Ordinal);
            Assert.DoesNotContain("DEV ONLY", body, StringComparison.Ordinal);
        }

        [Fact]
        public async Task EveryDemoAccountShouldBeAbleToSignIn()
        {
            using var factory = new DemoWebApplicationFactory();

            foreach (var account in SeedAccounts.Demo)
            {
                await factory.SignInAsync(account.Email, TestWebApplicationFactory.SeedPassword);
            }
        }

        [Fact]
        public async Task RegistrationShouldBeOff()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = factory.CreateClient();

            Assert.DoesNotContain("/Identity/Account/Register", await client.GetStringAsync(LoginUrl), StringComparison.Ordinal);

            var page = await client.GetAsync("/Identity/Account/Register");
            Assert.Equal(LoginUrl, page.RequestMessage!.RequestUri!.AbsolutePath);
            Assert.Contains("Registration is off in the demo", await page.Content.ReadAsStringAsync(), StringComparison.Ordinal);

            await client.PostWithTokenAsync("/Identity/Account/Register", new Dictionary<string, string>
            {
                ["Input.FirstName"] = "New",
                ["Input.LastName"] = "Visitor",
                ["Input.PhoneNumber"] = "604 555 0199",
                ["Input.Email"] = "new.visitor@example.com",
                ["Input.Password"] = AccountTestExtensions.Password,
                ["Input.ConfirmPassword"] = AccountTestExtensions.Password,
            });

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.False(await db.Users.AnyAsync(x => x.Email == "new.visitor@example.com"));
        }

        // The base factory sets a Brevo key, so this also proves a key does not turn sending on.
        [Fact]
        public void EmailShouldGoToTheOutboxEvenWithABrevoKey()
        {
            using var factory = new DemoWebApplicationFactory();

            Assert.IsType<DemoEmailService>(factory.Services.GetRequiredService<IEmailService>());
            Assert.IsType<DemoEmailService>(factory.Services.GetRequiredService<IEmailSender>());
        }

        [Fact]
        public async Task ABookingConfirmationShouldAppearInTheOutbox()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(CustomerEmail, TestWebApplicationFactory.SeedPassword);

            int serviceId;
            DateTimeOffset slot;
            using (var scope = factory.Services.CreateScope())
            {
                serviceId = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Services.Select(x => x.Id).FirstAsync();
                var day = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3));
                if (day.DayOfWeek == DayOfWeek.Sunday)
                {
                    day = day.AddDays(1);
                }

                slot = (await scope.ServiceProvider.GetRequiredService<IAvailabilityService>()
                    .GetAvailableSlotsAsync(day, serviceId, false)).Last();
            }

            await client.PostWithTokenAsync("/Services/BookAppointment", new Dictionary<string, string>
            {
                ["ServiceId"] = serviceId.ToString(CultureInfo.InvariantCulture),
                ["Date"] = slot.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                ["Time"] = slot.ToString("h:mm tt", CultureInfo.InvariantCulture),
                ["HasNailArt"] = "false",
            });

            var outbox = await factory.CreateClient().GetStringAsync(OutboxUrl);
            Assert.Contains("Your booking is confirmed", outbox, StringComparison.Ordinal);
            Assert.Contains("To " + CustomerEmail, outbox, StringComparison.Ordinal);
            Assert.Contains("sandbox=\"\"", outbox, StringComparison.Ordinal);
            Assert.Contains(slot.ToString("h:mm tt", CultureInfo.InvariantCulture), outbox, StringComparison.Ordinal);
            Assert.Contains("Hello Casey,", outbox, StringComparison.Ordinal);
            Assert.Contains("Montserrat, Arial, sans-serif", outbox, StringComparison.Ordinal);
        }

        // British Columbia is 7 hours behind UTC all year since March 2026. Before that, winters were 8.
        [Theory]
        [InlineData("2026-07-02T03:30:00", "Wednesday, 1 July 2026 8:30 PM")]
        [InlineData("2026-12-28T23:05:00", "Monday, 28 December 2026 4:05 PM")]
        [InlineData("2026-01-15T20:00:00", "Thursday, 15 January 2026 12:00 PM")]
        public async Task TheOutboxShouldShowPacificTime(string sentUtc, string expectedPacific)
        {
            using var factory = new DemoWebApplicationFactory();
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.DemoEmails.Add(new DemoEmail
                {
                    ToEmail = CustomerEmail,
                    Subject = "Subject",
                    HtmlBody = "Body",
                    SentOn = DateTime.Parse(sentUtc, CultureInfo.InvariantCulture),
                });
                await db.SaveChangesAsync();
            }

            var outbox = WebUtility.HtmlDecode(await factory.CreateClient().GetStringAsync(OutboxUrl));

            Assert.Contains($"To {CustomerEmail}, {expectedPacific} Pacific time", outbox, StringComparison.Ordinal);
        }

        // The outbox is public: a reset link in it would hand over the owner's account.
        [Fact]
        public async Task ThePublicOutboxShouldNotContainPasswordResetLinks()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = factory.CreateClient();

            await client.PostFormAsync(
                "/Identity/Account/ForgotPassword",
                new Dictionary<string, string> { ["Input.Email"] = SeedAccounts.AdminEmail });

            using var scope = factory.Services.CreateScope();
            var email = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().DemoEmails.SingleAsync();
            Assert.Equal(SeedAccounts.AdminEmail, email.ToEmail);
            Assert.DoesNotContain("href", email.HtmlBody, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("code=", email.HtmlBody, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("hidden in the demo", await client.GetStringAsync(OutboxUrl), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheOutboxShouldKeepOnlyTheNewestEmails()
        {
            using var factory = new DemoWebApplicationFactory();
            var sender = factory.Services.GetRequiredService<IEmailSender>();

            for (var i = 1; i <= DemoEmailService.MaxStoredEmails + 2; i++)
            {
                await sender.SendEmailAsync("a@example.com", "Email " + i, "body");
            }

            using var scope = factory.Services.CreateScope();
            var subjects = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                .DemoEmails.OrderBy(x => x.Id).Select(x => x.Subject).ToListAsync();
            Assert.Equal(DemoEmailService.MaxStoredEmails, subjects.Count);
            Assert.Equal("Email 3", subjects[0]);
        }
    }
}
