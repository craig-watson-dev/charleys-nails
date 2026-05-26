namespace BeautyBooking.Services.Data.Time
{
    using System;

    public interface ISystemClock
    {
        DateTimeOffset NowFakeUtc();
    }
}
