// Tests/CharleysNails.Web.Tests/Integration/TwoFactorTests.cs

namespace CharleysNails.Web.Tests.Integration
{
    using System;
    using System.Buffers.Binary;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Security.Cryptography;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// Two-factor authentication through the real pages, with codes generated the way an
    /// authenticator app does.
    /// </summary>
    public class TwoFactorTests
    {
        private const string Email = "two-factor@example.com";
        private const string LoginUrl = "/Identity/Account/Login";
        private const string CodeUrl = "/Identity/Account/LoginWith2fa";
        private const string RecoveryUrl = "/Identity/Account/LoginWithRecoveryCode";
        private const string ManageUrl = "/Identity/Account/Manage";
        private const string SetupUrl = ManageUrl + "/EnableAuthenticator";

        [Fact]
        public async Task TwoFactorShouldWorkFromSetupToRecoveryCode()
        {
            using var factory = new TestWebApplicationFactory("Production");
            await factory.CreateUserAsync(Email, GlobalConstants.CustomerRoleName);
            var client = await factory.SignInAsync(Email);

            // Set up: a wrong code is refused, the right one shows ten recovery codes.
            var setup = WebUtility.HtmlDecode(await client.GetStringAsync(SetupUrl));
            var key = Regex.Match(setup, "<kbd>([^<]+)</kbd>").Groups[1].Value.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
            Assert.Contains($"data-url=\"otpauth://totp/Charley%27s%20Nails:two-factor@example.com?secret={key}&", setup, StringComparison.Ordinal);
            Assert.Contains("qrcode.min.js", setup, StringComparison.Ordinal);

            var refused = await PostAsync(client, SetupUrl, "Input.Code", WrongCode(key));
            Assert.Equal(SetupUrl, PathOf(refused));

            var enabled = await PostAsync(client, SetupUrl, "Input.Code", Totp(key));
            Assert.Equal(ManageUrl + "/ShowRecoveryCodes", PathOf(enabled));
            var recoveryCodes = Regex.Matches(await enabled.Content.ReadAsStringAsync(), "<code class=\"recovery-code\">([^<]+)</code>")
                .Select(x => x.Groups[1].Value).ToList();
            Assert.Equal(10, recoveryCodes.Distinct().Count());

            var overview = await client.GetStringAsync(ManageUrl + "/TwoFactorAuthentication");
            Assert.Contains("<strong id=\"two-factor-status\">on</strong>", overview, StringComparison.Ordinal);
            Assert.Contains("Codes left: 10.", overview, StringComparison.Ordinal);

            // Authenticator code: the password alone is no longer enough.
            await SignOutAsync(client);
            await EnterPasswordAsync(client);
            Assert.False(await IsSignedInAsync(client));

            await EnterPasswordAsync(client);
            await PostAsync(client, CodeUrl, "Input.TwoFactorCode", WrongCode(key));
            Assert.False(await IsSignedInAsync(client));

            await EnterPasswordAsync(client);
            await PostAsync(client, CodeUrl, "Input.TwoFactorCode", Totp(key));
            Assert.True(await IsSignedInAsync(client));

            // Recovery code: works once.
            await SignOutAsync(client);
            await EnterPasswordAsync(client);
            await PostAsync(client, RecoveryUrl, "Input.RecoveryCode", recoveryCodes[0]);
            Assert.True(await IsSignedInAsync(client));

            await SignOutAsync(client);
            await EnterPasswordAsync(client);
            await PostAsync(client, RecoveryUrl, "Input.RecoveryCode", recoveryCodes[0]);
            Assert.False(await IsSignedInAsync(client));
        }

        // The password step expires after five minutes. These pages then threw an exception.
        [Theory]
        [InlineData(CodeUrl, "Input.TwoFactorCode")]
        [InlineData(RecoveryUrl, "Input.RecoveryCode")]
        public async Task TwoFactorPagesShouldGoToLoginWithoutThePasswordStep(string url, string field)
        {
            using var factory = new TestWebApplicationFactory("Production");
            var client = factory.CreateClient();

            var opened = await client.GetAsync(url);
            var posted = await client.PostWithTokenAsync(url, new Dictionary<string, string> { [field] = "123456" });

            Assert.Equal((HttpStatusCode.OK, LoginUrl), (opened.StatusCode, PathOf(opened)));
            Assert.Equal((HttpStatusCode.OK, LoginUrl), (posted.StatusCode, PathOf(posted)));
        }

        private static Task<HttpResponseMessage> PostAsync(HttpClient client, string url, string field, string value)
            => client.PostFormAsync(url, new Dictionary<string, string> { [field] = value });

        private static async Task EnterPasswordAsync(HttpClient client)
        {
            var response = await client.PostFormAsync(LoginUrl, new Dictionary<string, string>
            {
                ["Input.Email"] = Email,
                ["Input.Password"] = AccountTestExtensions.Password,
                ["Input.RememberMe"] = "false",
            });

            Assert.Equal(CodeUrl, PathOf(response));
        }

        private static async Task SignOutAsync(HttpClient client)
        {
            await client.PostWithTokenAsync("/Identity/Account/Logout");
            Assert.False(await IsSignedInAsync(client));
        }

        private static async Task<bool> IsSignedInAsync(HttpClient client)
            => PathOf(await client.GetAsync(ManageUrl)) == ManageUrl;

        private static string PathOf(HttpResponseMessage response)
            => response.RequestMessage!.RequestUri!.AbsolutePath;

        // The app accepts codes from a few minutes either side, so avoid all of those.
        private static string WrongCode(string key)
        {
            var valid = Enumerable.Range(-5, 11).Select(x => Totp(key, x)).ToHashSet();
            return Enumerable.Range(0, 100).Select(x => x.ToString("D6", CultureInfo.InvariantCulture)).First(x => !valid.Contains(x));
        }

        // RFC 6238 with the usual settings: SHA-1, 30-second steps, six digits.
        private static string Totp(string base32Key, int stepOffset = 0)
        {
            const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var bits = string.Concat(base32Key.Select(x => Convert.ToString(Alphabet.IndexOf(x, StringComparison.Ordinal), 2).PadLeft(5, '0')));
            var key = Enumerable.Range(0, bits.Length / 8).Select(i => Convert.ToByte(bits.Substring(i * 8, 8), 2)).ToArray();

            var counter = new byte[8];
            BinaryPrimitives.WriteInt64BigEndian(counter, (DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30) + stepOffset);

#pragma warning disable CA5350 // Authenticator apps use SHA-1.
            var hash = HMACSHA1.HashData(key, counter);
#pragma warning restore CA5350
            var number = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(hash[^1] & 15)) & int.MaxValue;
            return (number % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        }
    }
}
