// Tests/CharleysNails.Web.Tests/Integration/DeleteAccountTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The database refuses to delete a user row that roles or appointments point at, so closing
    /// an account strips the personal data and soft-deletes the row instead. EF InMemory does not
    /// enforce foreign keys; these tests check the resulting data, not the constraint.
    /// </summary>
    public class DeleteAccountTests
    {
        private const string Email = "delete-test@example.com";

        [Fact]
        public async Task ClosingAnAccountShouldRemovePersonalDataAndKeepAppointments()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            await AddRelatedDataAsync(factory, userId);
            var client = await factory.SignInAsync(Email);

            await PostDeleteAsync(client);

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var user = await db.Users.IgnoreQueryFilters().SingleOrDefaultAsync(u => u.Id == userId);

            Assert.NotNull(user);
            Assert.True(user!.IsDeleted);
            Assert.NotNull(user.DeletedOn);
            Assert.Null(user.Email);
            Assert.Null(user.NormalizedEmail);
            Assert.Null(user.PhoneNumber);
            Assert.Null(user.PasswordHash);
            Assert.DoesNotContain("delete-test", user.UserName!, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("delete-test", user.NormalizedUserName!, StringComparison.OrdinalIgnoreCase);
            Assert.NotEqual("Casey", user.FirstName);
            Assert.NotEqual("Customer", user.LastName);

            Assert.False(await db.UserRoles.AnyAsync(x => x.UserId == userId));
            Assert.False(await db.UserClaims.AnyAsync(x => x.UserId == userId));
            Assert.False(await db.UserLogins.AnyAsync(x => x.UserId == userId));
            Assert.False(await db.UserTokens.AnyAsync(x => x.UserId == userId));
            Assert.Equal(1, await db.Appointments.CountAsync(x => x.UserId == userId));
        }

        [Fact]
        public async Task TheEmailAddressShouldBeFreeToRegisterAgain()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            await PostDeleteAsync(await factory.SignInAsync(Email));

            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            await factory.SignInAsync(Email);
        }

        // The roles page already stops administrators removing their own Administrator role,
        // so that the site cannot be left without one. Closing the account must not bypass that.
        [Fact]
        public async Task AnAdministratorShouldNotBeAbleToCloseTheirOwnAccount()
        {
            using var factory = new TestWebApplicationFactory("Staging");
            var userId = await factory.CreateUserAsync(Email, GlobalConstants.AdministratorRoleName);

            await PostDeleteAsync(await factory.SignInAsync(Email));

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Equal(Email, (await db.Users.SingleAsync(u => u.Id == userId)).Email);
            Assert.True(await db.UserRoles.AnyAsync(x => x.UserId == userId));
        }

        private static async Task PostDeleteAsync(System.Net.Http.HttpClient client)
            => await client.PostFormAsync(
                "/Identity/Account/Manage/DeletePersonalData",
                new Dictionary<string, string> { ["Input.Password"] = AccountTestExtensions.Password });

        private static async Task AddRelatedDataAsync(WebApplicationFactory<Program> factory, string userId)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = (await userManager.FindByIdAsync(userId))!;
            await userManager.AddClaimAsync(user, new Claim("test", "value"));
            await userManager.AddLoginAsync(user, new UserLoginInfo("Test", "key", "Test"));
            await userManager.SetAuthenticationTokenAsync(user, "Test", "name", "value");

            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Appointments.Add(new Appointment
            {
                UserId = userId,
                ServiceId = await db.Services.Select(x => x.Id).FirstAsync(),
                AppointmentStatusId = await db.AppointmentStatuses.Select(x => x.Id).FirstAsync(),
                ScheduledFor = new DateTimeOffset(2026, 5, 25, 16, 0, 0, TimeSpan.Zero),
            });
            await db.SaveChangesAsync();
        }
    }
}
