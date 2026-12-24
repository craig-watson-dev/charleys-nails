// Web/CharleysNails.Web/Demo/DemoDatabase.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Tracks whether the demo's database can be used: it is awake, and startup has finished
    /// preparing it.
    /// </summary>
    public sealed class DemoDatabase
    {
        // Azure SQL pauses only after at least 15 idle minutes, so a recent answer can be trusted.
        private static readonly TimeSpan TrustedFor = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(1);

        private readonly object sync = new();
        private readonly IDatabaseProbe probe;
        private Task<bool>? check;
        private DateTime trustedUntil;
        private volatile bool isPrepared;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoDatabase"/> class.
        /// </summary>
        /// <param name="probe">Checks whether the database is awake.</param>
        public DemoDatabase(IDatabaseProbe probe)
        {
            this.probe = probe;
        }

        /// <summary>
        /// Records that startup has migrated and seeded the database.
        /// </summary>
        public void MarkPrepared() => this.isPrepared = true;

        /// <summary>
        /// Makes the next request check the database, because something has just failed.
        /// </summary>
        public void Distrust()
        {
            lock (this.sync)
            {
                this.trustedUntil = default;
            }
        }

        /// <summary>
        /// Waits until the database is awake, however long that takes. Used by startup.
        /// </summary>
        /// <param name="cancellationToken">Stops waiting.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task WaitUntilAwakeAsync(CancellationToken cancellationToken)
        {
            while (!await this.CheckAsync().WaitAsync(cancellationToken))
            {
                await Task.Delay(RetryDelay, cancellationToken);
            }
        }

        /// <summary>
        /// Waits a limited time for the database to be awake and prepared.
        /// </summary>
        /// <param name="patience">The longest time to wait.</param>
        /// <param name="cancellationToken">Stops waiting.</param>
        /// <returns><c>true</c> if the database can be used.</returns>
        public async Task<bool> IsReadyAsync(TimeSpan patience, CancellationToken cancellationToken)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(patience);

            try
            {
                while (!this.isPrepared || !await this.CheckAsync().WaitAsync(timeout.Token))
                {
                    await Task.Delay(RetryDelay, timeout.Token);
                }

                return true;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return false;
            }
        }

        // Requests share one check. It keeps running if they stop waiting for it.
        private Task<bool> CheckAsync()
        {
            lock (this.sync)
            {
                if (DateTime.UtcNow < this.trustedUntil)
                {
                    return Task.FromResult(true);
                }

                if (this.check == null || this.check.IsCompleted)
                {
                    this.check = Task.Run(this.RunCheckAsync);
                }

                return this.check;
            }
        }

        private async Task<bool> RunCheckAsync()
        {
            var isAwake = await this.probe.IsAwakeAsync();
            if (isAwake)
            {
                lock (this.sync)
                {
                    this.trustedUntil = DateTime.UtcNow + TrustedFor;
                }
            }

            return isAwake;
        }
    }
}
