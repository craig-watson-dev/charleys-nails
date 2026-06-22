namespace CharleysNails.Services.Data.Time
{
    using System;

    /// <summary>
    /// Provides an abstraction over the current UTC time.
    /// </summary>
    /// <remarks>
    /// This interface exists to make time-dependent services testable by allowing
    /// deterministic clock implementations to be injected during unit testing.
    /// </remarks>
    public interface ISystemClock
    {
        /// <summary>
        /// Gets the current UTC date and time.
        /// </summary>
        /// <returns>
        /// The current UTC <see cref="DateTimeOffset"/>.
        /// </returns>
        DateTimeOffset NowFakeUtc();
    }
}
