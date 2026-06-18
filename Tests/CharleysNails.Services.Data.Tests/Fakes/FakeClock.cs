namespace CharleysNails.Services.Data.Tests.Fakes
{
    using System;

    using CharleysNails.Services.Data.Time;

    public class FakeClock : ISystemClock
    {
        private readonly DateTimeOffset now;

        public FakeClock(DateTimeOffset now) => this.now = now;

        public DateTimeOffset NowFakeUtc() => this.now;
    }
}
