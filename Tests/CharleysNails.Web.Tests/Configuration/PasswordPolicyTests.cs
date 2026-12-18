// Tests/CharleysNails.Web.Tests/Configuration/PasswordPolicyTests.cs
namespace CharleysNails.Web.Tests.Configuration
{
    using CharleysNails.Data.Configurations;
    using Microsoft.AspNetCore.Identity;
    using Xunit;

    /// <summary>
    /// Pins the password policy recorded in the security audit (H-5). The unique-character
    /// rule was once lowered from 4 to 1 by an unrelated refactor without anything failing.
    /// </summary>
    public class PasswordPolicyTests
    {
        [Fact]
        public void PolicyShouldMatchTheSecurityAudit()
        {
            var options = new IdentityOptions();

            IdentityOptionsProvider.GetIdentityOptions(options);

            Assert.True(options.Password.RequireDigit);
            Assert.True(options.Password.RequireLowercase);
            Assert.True(options.Password.RequireUppercase);
            Assert.True(options.Password.RequireNonAlphanumeric);
            Assert.Equal(8, options.Password.RequiredLength);
            Assert.Equal(4, options.Password.RequiredUniqueChars);
        }
    }
}
