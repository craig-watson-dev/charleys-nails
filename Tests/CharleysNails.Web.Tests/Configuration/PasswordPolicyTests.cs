// Tests/CharleysNails.Web.Tests/Configuration/PasswordPolicyTests.cs
namespace CharleysNails.Web.Tests.Configuration
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    using CharleysNails.Data.Configurations;
    using CharleysNails.Web.Areas.Identity.Pages.Account;
    using CharleysNails.Web.Areas.Identity.Pages.Account.Manage;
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

        // Each form that sets a password has its own length check. It must ask for the same
        // minimum as the policy, or the form tells the user one number and Identity another.
        [Theory]
        [InlineData(typeof(RegisterModel.InputModel), "Password")]
        [InlineData(typeof(ResetPasswordModel.InputModel), "Password")]
        [InlineData(typeof(ChangePasswordModel.InputModel), "NewPassword")]
        [InlineData(typeof(SetPasswordModel.InputModel), "NewPassword")]
        public void PasswordFormsShouldUseThePolicyMinimumLength(Type inputModel, string propertyName)
        {
            var options = new IdentityOptions();
            IdentityOptionsProvider.GetIdentityOptions(options);

            var property = inputModel.GetProperty(propertyName);
            Assert.NotNull(property);
            var length = property!.GetCustomAttribute<StringLengthAttribute>();
            Assert.NotNull(length);

            Assert.Equal(options.Password.RequiredLength, length!.MinimumLength);
        }
    }
}
