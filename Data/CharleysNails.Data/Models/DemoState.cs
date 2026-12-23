// Data/CharleysNails.Data/Models/DemoState.cs
namespace CharleysNails.Data.Models
{
    using System;

    /// <summary>
    /// Single-row table that marks a database as belonging to demo mode and records its last
    /// reset. Demo mode refuses to wipe a database that has users but no such row.
    /// </summary>
    public class DemoState
    {
        /// <summary>
        /// The id of the only row.
        /// </summary>
        public const int SingleRowId = 1;

        /// <summary>
        /// Gets or sets the row id; always <see cref="SingleRowId"/>.
        /// </summary>
        public int Id { get; set; } = SingleRowId;

        /// <summary>
        /// Gets or sets when the last reset finished (UTC), or null while one is in progress.
        /// </summary>
        public DateTime? LastResetOn { get; set; }
    }
}
