namespace CharleysNails.Services.Data.Tests.Fakes
{
    using System;
    using System.Threading;

    /// <summary>
    /// Holds the timer it is asked for until the test fires it, so a timeout test does not have to wait.
    /// </summary>
    public sealed class ManualTimeProvider : TimeProvider
    {
        private Action? fire;

        /// <summary>
        /// Gets how long the timer was set for.
        /// </summary>
        public TimeSpan? DueTime { get; private set; }

        public void Fire() => this.fire!();

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            this.DueTime = dueTime;
            this.fire = () => callback(state);

            return new HeldTimer();
        }

        private sealed class HeldTimer : ITimer
        {
            public bool Change(TimeSpan dueTime, TimeSpan period) => true;

            public void Dispose()
            {
            }

            public System.Threading.Tasks.ValueTask DisposeAsync() => default;
        }
    }
}
