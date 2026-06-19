// Tests/CharleysNails.Services.Data.Tests/Fakes/FakeClock.cs //
namespace CharleysNails.Services.Data.Tests.Fakes
{
    using System;

    using CharleysNails.Services.Data.Time;

    /// <summary>
    /// Test clock implementation that returns a fixed date and time.
    /// </summary>
    public class FakeClock : ISystemClock
    {
        private readonly DateTimeOffset now;

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeClock"/> class.
        /// </summary>
        /// <param name="now">
        /// The fixed date and time returned by the fake clock.
        /// </param>
        public FakeClock(DateTimeOffset now)
        {
            this.now = now;
        }

        /// <inheritdoc/>
        public DateTimeOffset NowFakeUtc()
            => this.now;
    }
}
