namespace CharleysNails.Services.Data.Availability
{
    using System;

    /// <summary>
    /// A free appointment start time.
    /// </summary>
    /// <param name="ServiceId">The id of the service the time is free for.</param>
    /// <param name="ServiceName">The name of that service.</param>
    /// <param name="Start">The Pacific date and time. It has no UTC offset, so it cannot be converted by mistake.</param>
    /// <param name="Label">The date and time in words, such as "Saturday, 9 January 2027 2:30 PM".</param>
    /// <param name="HasNailArt">Whether the time was found with room for nail art, so a booking must match it.</param>
    public sealed record OpenSlot(int ServiceId, string ServiceName, DateTime Start, string Label, bool HasNailArt);
}
