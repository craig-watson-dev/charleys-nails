// Tests/CharleysNails.Web.Tests/Fakes/FakeClock.cs

namespace CharleysNails.Web.Tests.Fakes
{
    using System;

    using CharleysNails.Services.Data.Time;

    /// <summary>
    /// Clock that only moves when a test sets it, so time checks are deterministic.
    /// </summary>
    public class FakeClock : ISystemClock
    {
        public FakeClock(DateTimeOffset now)
        {
            this.Now = now;
        }

        public DateTimeOffset Now { get; set; }

        public DateTimeOffset NowFakeUtc()
            => this.Now;
    }
}
