// Web/CharleysNails.Web/Errors/EmbeddedPage.cs

namespace CharleysNails.Web.Errors
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Static HTML pages built into the app and held in memory, so sending one needs neither the
    /// database nor the site layout.
    /// </summary>
    internal static class EmbeddedPage
    {
        /// <summary>
        /// Reads a page and returns a handler that sends it. The caller sets the status code.
        /// </summary>
        /// <param name="fileName">The page's file name in the Errors folder.</param>
        /// <returns>The handler.</returns>
        /// <exception cref="InvalidOperationException">The page is missing from the build.</exception>
        public static RequestDelegate CreateHandler(string fileName)
        {
            // Read now, so a missing page stops startup instead of failing when it is needed.
            var resourceName = "CharleysNails.Web.Errors." + fileName;
            using var stream = typeof(EmbeddedPage).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");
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
