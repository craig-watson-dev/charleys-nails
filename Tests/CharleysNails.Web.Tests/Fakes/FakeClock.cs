// Tests/CharleysNails.Web.Tests/Fakes/FakeClock.cs

namespace CharleysNails.Web.Tests.Fakes
{
    using System;

    using CharleysNails.Services.Data.Time;

    /// <summary>
    /// Fixed clock so availability checks are deterministic.
    /// </summary>
    public class FakeClock : ISystemClock
    {
        private readonly DateTimeOffset now;

        public FakeClock(DateTimeOffset now)
        {
            this.now = now;
        }

        public DateTimeOffset NowFakeUtc()
            => this.now;
    }
}
