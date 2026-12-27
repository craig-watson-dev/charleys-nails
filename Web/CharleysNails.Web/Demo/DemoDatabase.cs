// Web/CharleysNails.Web/Demo/DemoDatabase.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Tracks whether the demo's database can be used: it is awake, prepared, and not due a reset.
    /// </summary>
    public sealed class DemoDatabase : IDisposable
    {
        // Azure SQL pauses only after at least 15 idle minutes, so a recent answer can be trusted.
        private static readonly TimeSpan TrustedFor = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(1);

        private readonly object sync = new();
        private readonly IDatabaseProbe probe;
        private readonly TimeProvider timeProvider;
        private readonly SemaphoreSlim resetRequests = new(0);
        private Task<bool>? check;
        private DateTime trustedUntil;
        private DateTime resetDueOn;
        private bool isPrepared;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoDatabase"/> class.
        /// </summary>
        /// <param name="probe">Checks whether the database is awake.</param>
        /// <param name="timeProvider">The clock that decides when a reset is due.</param>
        public DemoDatabase(IDatabaseProbe probe, TimeProvider timeProvider)
        {
            this.probe = probe;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Gets a value indicating whether the database is migrated and seeded, and not being reset.
        /// </summary>
        public bool IsPrepared
        {
            get
            {
                lock (this.sync)
                {
                    return this.isPrepared;
                }
            }
        }

        /// <inheritdoc/>
        public void Dispose() => this.resetRequests.Dispose();

        /// <summary>
        /// Records that the database has been migrated and seeded.
        /// </summary>
        /// <param name="nextResetDueOn">When the data must next be reset (UTC).</param>
        public void MarkPrepared(DateTime nextResetDueOn)
        {
            lock (this.sync)
            {
                this.resetDueOn = nextResetDueOn;
                this.isPrepared = true;
            }
        }

        /// <summary>
        /// Waits until a request arrives after the reset is due.
        /// </summary>
        /// <param name="cancellationToken">Stops waiting.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task WaitForResetRequestAsync(CancellationToken cancellationToken)
            => this.resetRequests.WaitAsync(cancellationToken);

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
        /// Waits a limited time for the database to be awake and prepared. If a reset is due, this
        /// requests it, and the database is not ready until it finishes.
        /// </summary>
        /// <param name="patience">The longest time to wait.</param>
        /// <param name="cancellationToken">Stops waiting.</param>
        /// <returns><c>true</c> if the database can be used.</returns>
        public async Task<bool> IsReadyAsync(TimeSpan patience, CancellationToken cancellationToken)
        {
            this.RequestResetIfDue();

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(patience);

            try
            {
                while (!this.IsPrepared || !await this.CheckAsync().WaitAsync(timeout.Token))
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

        // Only the first request after the due time finds the database still prepared.
        private void RequestResetIfDue()
        {
            lock (this.sync)
            {
                if (this.isPrepared && this.timeProvider.GetUtcNow().UtcDateTime > this.resetDueOn)
                {
                    this.isPrepared = false;
                    this.resetRequests.Release();
                }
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
