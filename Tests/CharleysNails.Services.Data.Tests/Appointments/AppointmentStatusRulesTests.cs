// Tests/CharleysNails.Services.Data.Tests/Appointments/AppointmentStatusRulesTests.cs

namespace CharleysNails.Services.Data.Tests.Appointments
{
    using System;

    using CharleysNails.Data.Common;
    using CharleysNails.Services.Data.Appointments;

    using Xunit;

    /// <summary>
    /// Pure unit tests for the time-gated appointment status rules (no database).
    /// </summary>
    public class AppointmentStatusRulesTests
    {
        private static readonly DateTimeOffset ScheduledFor =
            new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

        private const int DurationMinutes = 60;

        [Theory]
        [InlineData(-1, AppointmentTimeState.Future)]
        [InlineData(0, AppointmentTimeState.InProgress)]
        [InlineData(30, AppointmentTimeState.InProgress)]
        [InlineData(60, AppointmentTimeState.Past)]
        [InlineData(61, AppointmentTimeState.Past)]
        public void GetTimeStateReturnsExpectedState(int nowOffsetMinutes, AppointmentTimeState expected)
        {
            var now = ScheduledFor.AddMinutes(nowOffsetMinutes);

            var result = AppointmentStatusRules.GetTimeState(ScheduledFor, DurationMinutes, now);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetValidTransitionsForFutureAllowsConfirmDeclineCancel()
        {
            var result = AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.Future);

            Assert.Equal(3, result.Count);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Confirmed, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Declined, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Cancelled, result);
        }

        [Fact]
        public void GetValidTransitionsForInProgressAllowsCompleteAndCancel()
        {
            var result = AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.InProgress);

            Assert.Equal(2, result.Count);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Completed, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Cancelled, result);
        }

        [Fact]
        public void GetValidTransitionsForPastIsEmpty()
        {
            var result = AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.Past);

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Confirmed, true)]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Cancelled, true)]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Completed, false)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Completed, true)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Cancelled, true)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Confirmed, false)]
        [InlineData(AppointmentTimeState.Past, GlobalConstants.AppointmentStatuses.Completed, false)]
        [InlineData(AppointmentTimeState.Past, GlobalConstants.AppointmentStatuses.Cancelled, false)]
        public void IsValidTransitionReturnsExpectedResult(
            AppointmentTimeState timeState,
            string targetStatusName,
            bool expected)
        {
            var result = AppointmentStatusRules.IsValidTransition(timeState, targetStatusName);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Cancelled)]
        public void IsValidTransitionIgnoresCurrentStatus(AppointmentTimeState timeState, string targetStatusName)
        {
            // Time gates the change; the appointment's current status is irrelevant.
            // A future appointment that is already Cancelled can still be moved to another valid status.
            var result = AppointmentStatusRules.IsValidTransition(timeState, targetStatusName);

            Assert.True(result);
        }
    }
}
