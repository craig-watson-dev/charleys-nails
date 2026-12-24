// Web/CharleysNails.Web/Demo/DemoStartupService.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    /// <summary>
    /// Runs <see cref="DemoStartup"/> in the background, so the site can show the waking page
    /// while a paused database resumes. If it fails, the host stops the app.
    /// </summary>
    public sealed class DemoStartupService : BackgroundService
    {
        private readonly DemoDatabase database;
        private readonly IServiceScopeFactory scopeFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoStartupService"/> class.
        /// </summary>
        /// <param name="database">The demo database's state.</param>
        /// <param name="scopeFactory">Creates the scope that startup runs in.</param>
        public DemoStartupService(DemoDatabase database, IServiceScopeFactory scopeFactory)
        {
            this.database = database;
            this.scopeFactory = scopeFactory;
        }

        /// <inheritdoc/>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await this.database.WaitUntilAwakeAsync(stoppingToken);

            using var scope = this.scopeFactory.CreateScope();
            await DemoStartup.RunAsync(scope.ServiceProvider);
            this.database.MarkPrepared();
        }
    }
}
