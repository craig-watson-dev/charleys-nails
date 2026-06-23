// Services/CharleysNails.Services.Data/Time/ISystemClock.cs
namespace CharleysNails.Services.Data.Time
{
    using System;

    /// <summary>
    /// Provides an abstraction over the application's current time.
    /// </summary>
    /// <remarks>
    /// This interface exists to make time-dependent services testable by allowing
    /// deterministic clock implementations to be injected during unit testing.
    /// <para>
    /// Note: the value returned is NOT real UTC. The application currently uses a
    /// Phase 1 "fake UTC" convention in which the Pacific wall-clock time is stamped
    /// with a zero (+00:00) offset, matching how appointment times are stored. Callers
    /// must not treat the result as a true UTC instant or apply timezone conversions to
    /// it. See <see cref="PacificClock"/> for the full convention and the Phase 2 plan
    /// to replace it with timezone-aware storage.
    /// </para>
    /// </remarks>
    public interface ISystemClock
    {
        /// <summary>
        /// Gets the current time using the application's fake-UTC convention
        /// (Pacific wall-clock time stamped with a +00:00 offset).
        /// </summary>
        /// <returns>
        /// The current time as a <see cref="DateTimeOffset"/> with a zero UTC offset,
        /// where the numeric value is the Pacific wall-clock time, not real UTC.
        /// </returns>
        DateTimeOffset NowFakeUtc();
    }
}
