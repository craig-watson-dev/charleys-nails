// Web/CharleysNails.Web/Demo/DemoWakingMiddleware.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading.Tasks;

    using CharleysNails.Web.Errors;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Shows a page that keeps reloading itself while the demo's database is paused. It is sent
    /// at the address the visitor asked for, so the reload brings them to that page.
    /// </summary>
    public sealed class DemoWakingMiddleware
    {
        private const string ReloadSeconds = "10";

        // Long enough for a healthy database to answer, short enough not to look stuck.
        private static readonly TimeSpan PagePatience = TimeSpan.FromSeconds(2);

        // Forms and scripts cannot use the page, and reloading would lose what was typed, so they
        // wait for a resume (about a minute) instead. Azure cuts requests off at 230 seconds.
        private static readonly TimeSpan OtherPatience = TimeSpan.FromSeconds(100);

        private readonly RequestDelegate next;
        private readonly DemoDatabase database;
        private readonly ILogger<DemoWakingMiddleware> logger;
        private readonly RequestDelegate sendPage = EmbeddedPage.CreateHandler("DemoWaking.html");

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoWakingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware.</param>
        /// <param name="database">The demo database's state.</param>
        /// <param name="logger">The logger.</param>
        public DemoWakingMiddleware(RequestDelegate next, DemoDatabase database, ILogger<DemoWakingMiddleware> logger)
        {
            this.next = next;
            this.database = database;
            this.logger = logger;
        }

        /// <summary>
        /// Handles a request.
        /// </summary>
        /// <param name="context">The request's context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var isPage = IsPage(context.Request);
            if (!await this.database.IsReadyAsync(isPage ? PagePatience : OtherPatience, context.RequestAborted))
            {
                await this.SendWakingPageAsync(context);
                return;
            }

            try
            {
                await this.next(context);
            }
            catch (Exception exception) when (!context.RequestAborted.IsCancellationRequested)
            {
                // The database may have become unavailable since the last check.
                this.database.Distrust();
                if (!isPage || context.Response.HasStarted ||
                    await this.database.IsReadyAsync(PagePatience, context.RequestAborted))
                {
                    throw;
                }

                this.logger.LogWarning(exception, "A request failed because the database is unavailable.");
                await this.SendWakingPageAsync(context);
            }
        }

        private static bool IsReadOnly(HttpRequest request)
            => HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);

        // Browsers mark requests made by scripts with an empty destination.
        private static bool IsPage(HttpRequest request)
            => IsReadOnly(request) && request.Headers["Sec-Fetch-Dest"] != "empty";

        private Task SendWakingPageAsync(HttpContext context)
        {
            var response = context.Response;
            response.Clear();
            response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            response.Headers.CacheControl = "no-store";
            response.Headers.RetryAfter = ReloadSeconds;

            // Without an address this reloads the same one. An address that only accepts forms
            // cannot be reloaded, so those go to the home page.
            response.Headers["Refresh"] = IsReadOnly(context.Request) ? ReloadSeconds : ReloadSeconds + "; url=/";

            return this.sendPage(context);
        }
    }
}
