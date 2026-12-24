// Tests/CharleysNails.Services.Data.Tests/SeedAccountsTests.cs //

namespace CharleysNails.Services.Data.Tests
{
    using System.Linq;

    using CharleysNails.Data.Seeding;
    using Xunit;

    /// <summary>
    /// Tests the seeded account definitions.
    /// </summary>
    public class SeedAccountsTests
    {
        [Fact]
        public void PhoneNumbersShouldUseOneFormat()
        {
            var accounts = SeedAccounts.Standard.Concat(SeedAccounts.Demo);

            Assert.All(accounts, x => Assert.Matches(@"^604-555-01\d{2}$", x.PhoneNumber));
        }
    }
}
