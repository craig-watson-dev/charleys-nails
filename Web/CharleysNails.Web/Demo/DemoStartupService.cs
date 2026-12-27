// Web/CharleysNails.Web/Demo/DemoStartupService.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Runs <see cref="DemoStartup"/> in the background, so the site can show the waking page
    /// while a paused database resumes. Then runs it again each time a daily reset is requested.
    /// If the first run fails, the host stops the app; a failed reset is retried instead.
    /// </summary>
    public sealed class DemoStartupService : BackgroundService
    {
        private static readonly TimeSpan ResetRetryDelay = TimeSpan.FromSeconds(5);

        private readonly DemoDatabase database;
        private readonly IServiceScopeFactory scopeFactory;
        private readonly ILogger<DemoStartupService> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoStartupService"/> class.
        /// </summary>
        /// <param name="database">The demo database's state.</param>
        /// <param name="scopeFactory">Creates the scope that startup runs in.</param>
        /// <param name="logger">The logger.</param>
        public DemoStartupService(
            DemoDatabase database,
            IServiceScopeFactory scopeFactory,
            ILogger<DemoStartupService> logger)
        {
            this.database = database;
            this.scopeFactory = scopeFactory;
            this.logger = logger;
        }

        /// <inheritdoc/>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await this.PrepareAsync(stoppingToken);

            while (true)
            {
                await this.database.WaitForResetRequestAsync(stoppingToken);
                await this.ResetAsync(stoppingToken);
            }
        }

        private async Task PrepareAsync(CancellationToken stoppingToken)
        {
            await this.database.WaitUntilAwakeAsync(stoppingToken);

            using var scope = this.scopeFactory.CreateScope();
            this.database.MarkPrepared(await DemoStartup.RunAsync(scope.ServiceProvider));
        }

        // A request that was already running can make the wipe fail by adding a row. An interrupted
        // reset starts again from the wipe, so trying again is safe.
        private async Task ResetAsync(CancellationToken stoppingToken)
        {
            while (true)
            {
                try
                {
                    await this.PrepareAsync(stoppingToken);
                    return;
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    this.logger.LogError(exception, "The daily demo reset failed; trying again.");
                    this.database.Distrust();
                    await Task.Delay(ResetRetryDelay, stoppingToken);
                }
            }
        }
    }
}
