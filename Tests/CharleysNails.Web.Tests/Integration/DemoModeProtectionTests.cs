// Tests/CharleysNails.Web.Tests/Integration/DemoModeProtectionTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Web.Demo;
    using CharleysNails.Web.Tests.Infrastructure;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Demo accounts can look at everything but not damage it; the owner's administrator
    /// account, and every account outside demo mode, is unrestricted.
    /// </summary>
    public class DemoModeProtectionTests
    {
        private const string ManagerEmail = "manager@example.com";
        private const string Shared = TestWebApplicationFactory.SeedPassword;

        [Fact]
        public async Task DemoAdminShouldBeAbleToOpenEveryStaffAndAdminPage()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.DemoAdminEmail, Shared);
            var ids = await GetIdsAsync(factory);

            foreach (var url in new[]
            {
                "/Administration/Roles",
                "/Administration/Roles/ManageUser/" + ids.CustomerId,
                "/Administration/Roles/Edit/" + ids.CustomRoleId,
                "/Staff/Dashboard",
                "/Staff/Appointments",
                "/Staff/Salons/Edit",
                "/Staff/SalonServices",
                "/Staff/SalonServices/AddService",
                "/Staff/SalonServices/EditService/" + ids.ServiceId,
                "/Staff/Blogs",
                "/Staff/Blogs/AddBlog",
                "/Staff/Blogs/EditBlog/" + ids.BlogId,
            })
            {
                var response = await client.GetAsync(url);
                Assert.True(response.StatusCode == HttpStatusCode.OK, $"{url} returned {response.StatusCode}");
                Assert.Equal(url, response.RequestMessage!.RequestUri!.AbsolutePath);
            }
        }

        [Fact]
        public async Task OnlyDemoAdminShouldSeeRolesReadOnlyWithANote()
        {
            const string RolesUrl = "/Administration/Roles";
            const string Note = "Editing roles works on real accounts. It's turned off for shared demo accounts so visitors can't lock each other out.";
            const string DisabledSave = "<button type=\"submit\" class=\"btn btn-brand-confirm\" disabled=\"disabled\">\\s*<i class=\"fas fa-save\">";
            const string DisabledEdit = "<button [^>]*roleEditTrigger[^>]*disabled=";
            using var factory = new DemoWebApplicationFactory();
            var ids = await GetIdsAsync(factory);
            string builtInRoleId;
            using (var scope = factory.Services.CreateScope())
            {
                builtInRoleId = await GetDb(scope).Roles
                    .Where(x => x.Name == GlobalConstants.CustomerRoleName).Select(x => x.Id).SingleAsync();
            }

            var customEditUrl = RolesUrl + "/Edit/" + ids.CustomRoleId;
            var builtInEditUrl = RolesUrl + "/Edit/" + builtInRoleId;
            var manageUserUrl = RolesUrl + "/ManageUser/" + ids.CustomerId;

            var demo = await factory.SignInAsync(SeedAccounts.DemoAdminEmail, Shared);
            foreach (var url in new[] { RolesUrl, customEditUrl, builtInEditUrl, manageUserUrl })
            {
                var response = await demo.GetAsync(url);
                Assert.Equal(url, response.RequestMessage!.RequestUri!.AbsolutePath);
                Assert.Contains(Note, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            }

            var demoIndex = await demo.GetStringAsync(RolesUrl);
            Assert.DoesNotMatch(DisabledEdit, demoIndex);
            Assert.Matches("<input [^>]*id=\"roleInlineEditName\"[^>]*disabled=", demoIndex);
            Assert.Matches(DisabledSave, demoIndex);

            foreach (var url in new[] { customEditUrl, builtInEditUrl })
            {
                var body = await demo.GetStringAsync(url);
                Assert.Matches("<input [^>]*disabled=\"disabled\"[^>]*name=\"Name\"", body);
                Assert.Matches(DisabledSave, body);
            }

            // Every button that would change a role is disabled: Add, and Assign or Unassign on each row.
            const string RoleChangeButton = "<button type=\"submit\"[^>]*>\\s*<i class=\"fas fa-(plus|user-plus|user-minus|trash-alt)\">";
            foreach (var url in new[] { RolesUrl, manageUserUrl })
            {
                var buttons = Regex.Matches(await demo.GetStringAsync(url), RoleChangeButton);
                Assert.NotEmpty(buttons);
                Assert.All(buttons, x => Assert.Contains(" disabled=\"disabled\"", x.Value, StringComparison.Ordinal));
            }

            Assert.Contains("title=\"Built-in roles cannot be renamed\"", demoIndex, StringComparison.Ordinal);
            Assert.Contains(CustomRolesSeeder.ReceptionistRoleName + " (0)", demoIndex, StringComparison.Ordinal);

            var owner = await factory.SignInAsync(SeedAccounts.AdminEmail, DemoWebApplicationFactory.AdminPassword);
            foreach (var url in new[] { RolesUrl, manageUserUrl })
            {
                var buttons = Regex.Matches(await owner.GetStringAsync(url), RoleChangeButton);
                Assert.NotEmpty(buttons);
                Assert.All(buttons, x => Assert.DoesNotContain(" disabled", x.Value, StringComparison.Ordinal));
            }

            foreach (var url in new[] { RolesUrl, customEditUrl, manageUserUrl })
            {
                var body = await owner.GetStringAsync(url);
                Assert.DoesNotContain("demo-note", body, StringComparison.Ordinal);
                Assert.DoesNotMatch(DisabledSave, body);
            }

            Assert.Matches(DisabledEdit, await owner.GetStringAsync(RolesUrl));
            Assert.Equal(RolesUrl, (await owner.GetAsync(builtInEditUrl)).RequestMessage!.RequestUri!.AbsolutePath);
        }

        [Fact]
        public async Task DemoAdminShouldNotBeAbleToChangeRoles()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.DemoAdminEmail, Shared);
            var ids = await GetIdsAsync(factory);

            foreach (var (url, fields) in RoleChanges(ids))
            {
                await AssertBlockedAsync(factory, () => client.PostWithTokenAsync(url, fields), url);
            }
        }

        [Theory]
        [InlineData(SeedAccounts.DemoAdminEmail)]
        [InlineData(ManagerEmail)]
        public async Task DemoAccountsShouldNotBeAbleToRemoveServicesOrPosts(string email)
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(email, Shared);
            var ids = await GetIdsAsync(factory);

            foreach (var url in Toggles(ids))
            {
                var body = await AssertBlockedAsync(factory, () => client.PostWithTokenAsync(url), url);
                Assert.False(JsonDocument.Parse(body).RootElement.GetProperty("success").GetBoolean());
            }
        }

        [Fact]
        public async Task DemoAdminShouldNotBeAbleToUploadImages()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.DemoAdminEmail, Shared);
            var ids = await GetIdsAsync(factory);

            foreach (var (url, fields) in Uploads(ids))
            {
                await AssertBlockedAsync(factory, () => client.PostWithTokenAsync(url, fields, imageBytes: 100), url);
            }

            Assert.Empty(Directory.GetFiles(factory.UploadsFolder));
        }

        // The salon's phone number is in the footer of every page.
        [Theory]
        [InlineData(SeedAccounts.DemoAdminEmail)]
        [InlineData(ManagerEmail)]
        public async Task DemoAccountsShouldNotBeAbleToEditTheSalon(string email)
        {
            const string Url = "/Staff/Salons/Edit";
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(email, Shared);
            var fields = SalonFields(await GetIdsAsync(factory));
            fields["Phone"] = "604-555-0142";

            await AssertBlockedAsync(factory, () => client.PostWithTokenAsync(Url, fields), Url);

            using var scope = factory.Services.CreateScope();
            Assert.Equal("604-555-0100", (await GetDb(scope).Salons.SingleAsync()).Phone);
        }

        [Fact]
        public async Task DemoAdminShouldStillBeAbleToEditText()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.DemoAdminEmail, Shared);
            var ids = await GetIdsAsync(factory);

            await client.PostWithTokenAsync("/Staff/SalonServices/EditService/" + ids.ServiceId, ServiceFields());

            using var scope = factory.Services.CreateScope();
            Assert.Equal("Edited", (await GetDb(scope).Services.SingleAsync(x => x.Id == ids.ServiceId)).Name);
        }

        [Theory]
        [InlineData("DeletePersonalData")]
        [InlineData("ChangePassword")]
        [InlineData("SetPassword")]
        [InlineData("Email?handler=ChangeEmail")]
        [InlineData("EnableAuthenticator")]
        [InlineData("Disable2fa")]
        [InlineData("ResetAuthenticator")]
        [InlineData("GenerateRecoveryCodes")]
        public async Task DemoAccountsShouldNotBeAbleToChangeHowTheySignIn(string page)
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(ManagerEmail, Shared);

            await AssertBlockedAsync(
                factory,
                () => client.PostWithTokenAsync("/Identity/Account/Manage/" + page, new Dictionary<string, string>
                {
                    ["Input.Password"] = Shared,
                    ["Input.OldPassword"] = Shared,
                    ["Input.NewPassword"] = AccountTestExtensions.Password,
                    ["Input.ConfirmPassword"] = AccountTestExtensions.Password,
                    ["Input.NewEmail"] = "taken@example.com",
                }),
                page);
            await factory.SignInAsync(ManagerEmail, Shared);
        }

        [Theory]
        [InlineData(SeedAccounts.DemoAdminEmail)]
        [InlineData(ManagerEmail)]
        [InlineData("casey.customer@example.com")]
        public async Task DemoAccountsShouldNotBeAbleToDeleteThemselves(string email)
        {
            const string Url = "/Identity/Account/Manage/DeletePersonalData";
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(email, Shared);
            var fields = new Dictionary<string, string> { ["Input.Password"] = Shared };

            await AssertBlockedAsync(factory, () => client.PostWithTokenAsync(Url, fields), Url);
            await factory.SignInAsync(email, Shared);
        }

        // Covers routes the filter cannot see, such as the signed-out password reset page.
        [Fact]
        public async Task TheUserManagerShouldProtectDemoAccountsButNotTheOwners()
        {
            using var factory = new DemoWebApplicationFactory();
            factory.CreateClient();
            using var scope = factory.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var demo = (await users.FindByEmailAsync(ManagerEmail))!;
            var owner = (await users.FindByEmailAsync(SeedAccounts.AdminEmail))!;
            const string NewPassword = AccountTestExtensions.Password;
            const string NewEmail = "moved@example.com";

            Assert.False((await users.ResetPasswordAsync(demo, await users.GeneratePasswordResetTokenAsync(demo), NewPassword)).Succeeded);
            Assert.False((await users.ChangePasswordAsync(demo, Shared, NewPassword)).Succeeded);
            Assert.False((await users.RemovePasswordAsync(demo)).Succeeded);
            Assert.False((await users.AddPasswordAsync(demo, NewPassword)).Succeeded);
            Assert.False((await users.ChangeEmailAsync(demo, NewEmail, await users.GenerateChangeEmailTokenAsync(demo, NewEmail))).Succeeded);
            Assert.False((await users.SetEmailAsync(demo, NewEmail)).Succeeded);
            Assert.False((await users.SetUserNameAsync(demo, NewEmail)).Succeeded);
            Assert.False((await users.SetTwoFactorEnabledAsync(demo, true)).Succeeded);
            Assert.False((await users.DeleteAsync(demo)).Succeeded);
            Assert.True(await users.CheckPasswordAsync(demo, Shared));

            Assert.True((await users.ResetPasswordAsync(owner, await users.GeneratePasswordResetTokenAsync(owner), NewPassword)).Succeeded);
            Assert.True((await users.SetTwoFactorEnabledAsync(owner, true)).Succeeded);
        }

        [Fact]
        public async Task FailedLoginsShouldLockTheOwnersAccountButNotDemoAccounts()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = factory.CreateClient();

            foreach (var email in new[] { ManagerEmail, SeedAccounts.AdminEmail })
            {
                for (var attempt = 0; attempt < 6; attempt++)
                {
                    await client.PostFormAsync("/Identity/Account/Login", new Dictionary<string, string>
                    {
                        ["Input.Email"] = email,
                        ["Input.Password"] = "Wrong#Passw0rd!",
                        ["Input.RememberMe"] = "false",
                    });
                }
            }

            using var scope = factory.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Assert.False(await users.IsLockedOutAsync((await users.FindByEmailAsync(ManagerEmail))!));
            Assert.True(await users.IsLockedOutAsync((await users.FindByEmailAsync(SeedAccounts.AdminEmail))!));
        }

        [Fact]
        public async Task TheOwnersAccountShouldBeUnrestrictedInDemoMode()
        {
            using var factory = new DemoWebApplicationFactory();

            await AssertActionsWorkAsync(
                factory,
                await factory.SignInAsync(SeedAccounts.AdminEmail, DemoWebApplicationFactory.AdminPassword));
            Assert.NotEmpty(Directory.GetFiles(factory.UploadsFolder));
        }

        // The same address that is restricted in demo mode is an ordinary account without it.
        [Fact]
        public async Task NobodyShouldBeRestrictedOutsideDemoMode()
        {
            var webRoot = Directory.CreateTempSubdirectory("cn-demo-off-").FullName;
            try
            {
                using var root = new TestWebApplicationFactory("Development");
                using var factory = root.WithWebHostBuilder(builder => builder.UseWebRoot(webRoot));
                await factory.CreateUserAsync(SeedAccounts.DemoAdminEmail, GlobalConstants.AdministratorRoleName);

                await AssertActionsWorkAsync(factory, await factory.SignInAsync(SeedAccounts.DemoAdminEmail));
            }
            finally
            {
                Directory.Delete(webRoot, recursive: true);
            }
        }

        // The edit pages used to skip the size check the add pages had.
        [Fact]
        public async Task ImagesOverOneMegabyteShouldBeRejectedEverywhere()
        {
            using var factory = new DemoWebApplicationFactory();
            var client = await factory.SignInAsync(SeedAccounts.AdminEmail, DemoWebApplicationFactory.AdminPassword);
            var ids = await GetIdsAsync(factory);

            foreach (var (url, fields) in Uploads(ids))
            {
                var before = await SnapshotAsync(factory);
                await client.PostWithTokenAsync(url, fields, imageBytes: (1024 * 1024) + 1);
                Assert.True(before == await SnapshotAsync(factory), url + " accepted a large image");
            }

            Assert.Empty(Directory.GetFiles(factory.UploadsFolder));
        }

        private static async Task AssertActionsWorkAsync(WebApplicationFactory<Program> factory, HttpClient client)
        {
            var ids = await GetIdsAsync(factory);
            var actions = RoleChanges(ids).Select(x => (x.Url, x.Fields, ImageBytes: 0))
                .Concat(Toggles(ids).Select(url => (Url: url, Fields: new Dictionary<string, string>(), ImageBytes: 0)))
                .Concat(Toggles(ids).Select(url => (Url: url, Fields: new Dictionary<string, string>(), ImageBytes: 0)))
                .Concat(Uploads(ids).Select(x => (x.Url, x.Fields, ImageBytes: 100)));

            foreach (var (url, fields, imageBytes) in actions)
            {
                var before = await SnapshotAsync(factory);
                var response = await client.PostWithTokenAsync(url, fields, imageBytes);

                Assert.DoesNotContain(DemoOptions.BlockedMessage, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
                Assert.True(before != await SnapshotAsync(factory), url + " changed nothing");
            }
        }

        private static async Task<string> AssertBlockedAsync(
            WebApplicationFactory<Program> factory,
            Func<Task<HttpResponseMessage>> post,
            string action)
        {
            var before = await SnapshotAsync(factory);
            var response = await post();
            var body = await response.Content.ReadAsStringAsync();

            Assert.True(response.StatusCode == HttpStatusCode.OK, $"{action} returned {response.StatusCode}");
            Assert.True(body.Contains(DemoOptions.BlockedMessage, StringComparison.Ordinal), action + " showed no message");
            Assert.True(before == await SnapshotAsync(factory), action + " changed data");
            return body;
        }

        // Ordered so each one still has something to change when they run in sequence.
        private static IEnumerable<(string Url, Dictionary<string, string> Fields)> RoleChanges(Ids ids)
        {
            yield return ("/Administration/Roles/Create", new() { ["NewRole.Name"] = "Stylist" });
            yield return ("/Administration/Roles/Edit", new() { ["Id"] = ids.CustomRoleId, ["Name"] = "Renamed" });
            yield return ("/Administration/Roles/Delete/" + ids.CustomRoleId, new());
            yield return ("/Administration/Roles/AssignRole", new() { ["userId"] = ids.CustomerId, ["roleName"] = GlobalConstants.SalonManagerRoleName });
            yield return ("/Administration/Roles/UnassignRole", new() { ["userId"] = ids.CustomerId, ["roleName"] = GlobalConstants.CustomerRoleName });
        }

        private static string[] Toggles(Ids ids) => new[]
        {
            "/Staff/SalonServices/ToggleService?serviceId=" + ids.ServiceId,
            "/Staff/Blogs/ToggleBlog?blogId=" + ids.BlogId,
        };

        private static IEnumerable<(string Url, Dictionary<string, string> Fields)> Uploads(Ids ids)
        {
            var blog = new Dictionary<string, string> { ["Title"] = "A new title", ["Content"] = new string('c', 800) };

            yield return ("/Staff/SalonServices/AddService", ServiceFields());
            yield return ("/Staff/SalonServices/EditService/" + ids.ServiceId, ServiceFields());
            yield return ("/Staff/Blogs/AddBlog", blog);
            yield return ("/Staff/Blogs/EditBlog/" + ids.BlogId, blog);
            yield return ("/Staff/Salons/Edit", SalonFields(ids));
        }

        private static Dictionary<string, string> SalonFields(Ids ids) => new()
        {
            ["Id"] = ids.SalonId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["Name"] = "Edited salon",
            ["City"] = "Vancouver",
            ["Address"] = "1 Test Street",
            ["Phone"] = "604-555-0100",
            ["ContactEmail"] = "salon@example.com",
            ["ImageUrl"] = "/Images/x.png",
        };

        private static Dictionary<string, string> ServiceFields() => new()
        {
            ["Name"] = "Edited",
            ["Description"] = new string('d', 100),
            ["Price"] = "50",
            ["DurationMinutes"] = "45",
        };

        private static ApplicationDbContext GetDb(IServiceScope scope)
            => scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        private static async Task<Ids> GetIdsAsync(WebApplicationFactory<Program> factory)
        {
            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);
            var role = new ApplicationRole("Trainee");
            await scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>().CreateAsync(role);

            return new Ids(
                role.Id,
                await db.Users.Where(x => x.Email == "riley.chen@example.com").Select(x => x.Id).SingleAsync(),
                await db.Services.Select(x => x.Id).FirstAsync(),
                await db.BlogPosts.Select(x => x.Id).FirstAsync(),
                await db.Salons.Select(x => x.Id).SingleAsync());
        }

        private static async Task<string> SnapshotAsync(WebApplicationFactory<Program> factory)
        {
            using var scope = factory.Services.CreateScope();
            var db = GetDb(scope);
            return JsonSerializer.Serialize(new
            {
                Roles = await db.Roles.OrderBy(x => x.Id).Select(x => new { x.Id, x.Name }).ToListAsync(),
                UserRoles = await db.UserRoles.OrderBy(x => x.UserId).ThenBy(x => x.RoleId).Select(x => new { x.UserId, x.RoleId }).ToListAsync(),
                Users = await db.Users.IgnoreQueryFilters().OrderBy(x => x.Id).Select(x => new { x.Id, x.Email, x.PasswordHash, x.TwoFactorEnabled, x.IsDeleted }).ToListAsync(),
                Services = await db.Services.OrderBy(x => x.Id).Select(x => new { x.Id, x.Name, x.ImageUrl, x.IsAvailable }).ToListAsync(),
                Posts = await db.BlogPosts.IgnoreQueryFilters().OrderBy(x => x.Id).Select(x => new { x.Id, x.Title, x.ImageUrl, x.IsDeleted }).ToListAsync(),
                Salons = await db.Salons.Select(x => new { x.Name, x.ImageUrl }).ToListAsync(),
            });
        }

        private sealed record Ids(string CustomRoleId, string CustomerId, int ServiceId, int BlogId, int SalonId);
    }
}
