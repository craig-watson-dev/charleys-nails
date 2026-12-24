// Web/CharleysNails.Web/Errors/ServerErrorPage.cs

namespace CharleysNails.Web.Errors
{
    using System;

    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// The page shown for an unhandled exception. It is static HTML held in memory, because the
    /// site layout needs the database for a signed-in user: when the database is what failed, an
    /// error page using the layout fails too, and the visitor gets the browser's own error page.
    /// </summary>
    public static class ServerErrorPage
    {
        /// <summary>
        /// Reads the page and returns a handler that sends it.
        /// </summary>
        /// <returns>A handler for the exception handling middleware, which sets the status code.</returns>
        /// <exception cref="InvalidOperationException">The page is missing from the build.</exception>
        public static RequestDelegate CreateHandler() => EmbeddedPage.CreateHandler("ServerError.html");
    }
}
