namespace CharleysNails.Services.Data.Tests.Common
{
    using System;
    using System.Linq;

    using CharleysNails.Data.Common;
    using Xunit;

    public class BcHolidaysTests
    {
        [Fact]
        public void EveryHolidayIn2027ShouldBeOnItsDate()
            => Assert.Equal(
                [
                    (new DateOnly(2027, 1, 1), "New Year's Day"),
                    (new DateOnly(2027, 2, 15), "Family Day"),
                    (new DateOnly(2027, 3, 26), "Good Friday"),
                    (new DateOnly(2027, 5, 24), "Victoria Day"),
                    (new DateOnly(2027, 7, 1), "Canada Day"),
                    (new DateOnly(2027, 8, 2), "BC Day"),
                    (new DateOnly(2027, 9, 6), "Labour Day"),
                    (new DateOnly(2027, 9, 30), "National Day for Truth and Reconciliation"),
                    (new DateOnly(2027, 10, 11), "Thanksgiving"),
                    (new DateOnly(2027, 11, 11), "Remembrance Day"),
                    (new DateOnly(2027, 12, 25), "Christmas Day"),
                ],
                BcHolidays.GetForYear(2027));

        // 2285 has the earliest Easter there can be, 22 March, and 2038 the latest, 25 April.
        [Theory]
        [InlineData(2024, 3, 29)]
        [InlineData(2025, 4, 18)]
        [InlineData(2026, 4, 3)]
        [InlineData(2028, 4, 14)]
        [InlineData(2038, 4, 23)]
        [InlineData(2285, 3, 20)]
        public void GoodFridayShouldBeTwoDaysBeforeEaster(int year, int month, int day)
            => Assert.Equal("Good Friday", BcHolidays.GetName(new DateOnly(year, month, day)));

        // When 25 May is itself a Monday, the holiday is a week earlier.
        [Fact]
        public void VictoriaDayShouldBeBeforeTheTwentyFifth()
        {
            Assert.Equal("Victoria Day", BcHolidays.GetName(new DateOnly(2026, 5, 18)));
            Assert.Null(BcHolidays.GetName(new DateOnly(2026, 5, 25)));
        }

        // Christmas Day 2027 is a Saturday, and Canada Day 2029 a Sunday.
        [Theory]
        [InlineData(2027, 12, 27)]
        [InlineData(2029, 7, 2)]
        public void AHolidayOnAWeekendShouldHaveNoSubstituteDay(int year, int month, int day)
            => Assert.Null(BcHolidays.GetName(new DateOnly(year, month, day)));

        [Fact]
        public void UpcomingHolidaysShouldIncludeTodayAndContinueIntoNextYear()
        {
            var upcoming = BcHolidays.GetUpcoming(new DateOnly(2026, 12, 25));

            Assert.Equal((new DateOnly(2026, 12, 25), "Christmas Day"), upcoming[0]);
            Assert.Equal((new DateOnly(2027, 1, 1), "New Year's Day"), upcoming[1]);
            Assert.Equal(11, upcoming.Select(x => x.Name).Distinct().Count());
            Assert.Equal(11, upcoming.Count);
        }

        // Good Friday 2027 is followed by a Saturday, and Christmas Day 2027 by a Sunday.
        [Theory]
        [InlineData("2027-03-26", "2027-03-27")]
        [InlineData("2027-12-25", "2027-12-27")]
        public void TheNextOpenDayShouldSkipSundays(string holiday, string expected)
            => Assert.Equal(
                DateOnly.Parse(expected),
                GlobalConstants.AppointmentSettings.GetNextOpenDay(DateOnly.Parse(holiday)));
    }
}
