// Web/CharleysNails.Web/Errors/ServerErrorPage.cs

namespace CharleysNails.Web.Errors
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// The page shown for an unhandled exception. It is static HTML held in memory, because the
    /// site layout needs the database for a signed-in user: when the database is what failed, an
    /// error page using the layout fails too, and the visitor gets the browser's own error page.
    /// </summary>
    public static class ServerErrorPage
    {
        private const string ResourceName = "CharleysNails.Web.Errors.ServerError.html";

        /// <summary>
        /// Reads the page and returns a handler that sends it.
        /// </summary>
        /// <returns>A handler for the exception handling middleware, which sets the status code.</returns>
        /// <exception cref="InvalidOperationException">The page is missing from the build.</exception>
        public static RequestDelegate CreateHandler()
        {
            // Read now, so a missing page stops startup instead of failing while handling an error.
            using var stream = typeof(ServerErrorPage).Assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' was not found.");
            using var reader = new StreamReader(stream);
            var html = reader.ReadToEnd();

            return context => SendAsync(context, html);
        }

        private static Task SendAsync(HttpContext context, string html)
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            return HttpMethods.IsHead(context.Request.Method)
                ? Task.CompletedTask
                : context.Response.WriteAsync(html);
        }
    }
}
