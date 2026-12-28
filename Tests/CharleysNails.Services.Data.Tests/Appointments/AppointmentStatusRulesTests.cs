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
        private const int DurationMinutes = 60;

        private static readonly DateTimeOffset ScheduledFor =
            new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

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
            var result = AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Pending);

            Assert.Equal(3, result.Count);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Confirmed, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Declined, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Cancelled, result);
        }

        [Fact]
        public void GetValidTransitionsForInProgressAllowsCompleteAndCancel()
        {
            var result = AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Pending);

            Assert.Equal(2, result.Count);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Completed, result);
            Assert.Contains(GlobalConstants.AppointmentStatuses.Cancelled, result);
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Pending)]
        [InlineData(GlobalConstants.AppointmentStatuses.Declined)]
        [InlineData(GlobalConstants.AppointmentStatuses.Cancelled)]
        [InlineData(GlobalConstants.AppointmentStatuses.NoShow)]
        public void GetValidTransitionsForPastIsEmpty(string currentStatusName)
        {
            Assert.Empty(AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.Past, currentStatusName));
        }

        // Confirmed appointments become Completed when they end, so both must allow it.
        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Confirmed)]
        [InlineData(GlobalConstants.AppointmentStatuses.Completed)]
        public void NoShowIsTheOnlyChangeForAPastConfirmedAppointment(string currentStatusName)
        {
            Assert.Equal(
                new[] { GlobalConstants.AppointmentStatuses.NoShow },
                AppointmentStatusRules.GetValidTransitions(AppointmentTimeState.Past, currentStatusName));
        }

        [Theory]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Confirmed, false)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Confirmed, true)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Pending, false)]
        [InlineData(AppointmentTimeState.InProgress, GlobalConstants.AppointmentStatuses.Cancelled, false)]
        public void NoShowNeedsAConfirmedAppointmentThatHasStarted(
            AppointmentTimeState timeState,
            string currentStatusName,
            bool expected)
        {
            Assert.Equal(
                expected,
                AppointmentStatusRules.IsValidTransition(timeState, currentStatusName, GlobalConstants.AppointmentStatuses.NoShow));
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
            var result = AppointmentStatusRules.IsValidTransition(timeState, GlobalConstants.AppointmentStatuses.Confirmed, targetStatusName);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(AppointmentTimeState.Future, GlobalConstants.AppointmentStatuses.Confirmed)]
        public void CancelledFutureAppointmentsCanStillBeChanged(AppointmentTimeState timeState, string targetStatusName)
        {
            // A future appointment that is already Cancelled can still be moved to another valid status.
            var result = AppointmentStatusRules.IsValidTransition(timeState, GlobalConstants.AppointmentStatuses.Cancelled, targetStatusName);

            Assert.True(result);
        }
    }
}
