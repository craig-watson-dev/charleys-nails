// Tests/CharleysNails.Web.Tests/Integration/AvailableDaysValidationTests.cs
namespace CharleysNails.Web.Tests.Integration
{
    using System.Net;
    using System.Threading.Tasks;

    using CharleysNails.Web.Tests.Infrastructure;
    using Xunit;

    /// <summary>
    /// The calendar's month lookup is anonymous, so a bad year or month must be answered with
    /// 400 rather than an unhandled exception.
    /// </summary>
    public class AvailableDaysValidationTests
    {
        [Theory]
        [InlineData(2030, 0)]
        [InlineData(2030, 13)]
        [InlineData(2030, -1)]
        [InlineData(0, 6)]
        [InlineData(-5, 6)]
        [InlineData(10000, 6)]
        public async Task OutOfRangeYearOrMonthShouldReturnBadRequest(int year, int month)
        {
            using var factory = new TestWebApplicationFactory("Production");

            var response = await factory.CreateClient().GetAsync(
                $"/Services/AvailableDays?serviceId=1&hasNailArt=false&year={year}&month={month}");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Theory]
        [InlineData(2030, 1)]
        [InlineData(2030, 12)]
        [InlineData(2028, 2)]
        public async Task ValidYearAndMonthShouldReturnOk(int year, int month)
        {
            using var factory = new TestWebApplicationFactory("Production");

            var response = await factory.CreateClient().GetAsync(
                $"/Services/AvailableDays?serviceId=1&hasNailArt=false&year={year}&month={month}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
