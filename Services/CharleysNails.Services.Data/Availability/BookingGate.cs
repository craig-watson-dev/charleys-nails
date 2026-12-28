// Services/CharleysNails.Services.Data/Availability/BookingGate.cs
namespace CharleysNails.Services.Data.Availability
{
    using System.Threading;

    /// <summary>
    /// Serializes "is the slot still free?" + "take the slot", so two requests for the same slot
    /// cannot both pass the check. Process-wide: correct while the app runs as a single instance.
    /// Scaling out would need a database-level guard instead.
    /// </summary>
    public static class BookingGate
    {
        /// <summary>
        /// Gets the semaphore to hold while checking and taking a slot. It is not re-entrant.
        /// </summary>
        public static SemaphoreSlim Instance { get; } = new(1, 1);
    }
}
