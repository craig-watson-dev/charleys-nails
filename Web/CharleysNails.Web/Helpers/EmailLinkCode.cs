// Web/CharleysNails.Web/Helpers/EmailLinkCode.cs

namespace CharleysNails.Web.Helpers
{
    using System;
    using System.Text;

    using Microsoft.AspNetCore.WebUtilities;

    /// <summary>
    /// Reads the code in the links that account emails contain.
    /// </summary>
    public static class EmailLinkCode
    {
        /// <summary>
        /// Shown when a link cannot be used. The account pages show messages that start with
        /// "Error" as errors.
        /// </summary>
        public const string InvalidLinkMessage =
            "Error: This link is not valid. It may have expired or already been used.";

        /// <summary>
        /// Decodes the code from a link.
        /// </summary>
        /// <param name="code">The encoded code.</param>
        /// <returns>The code, or null if it is malformed, for example because the link was cut short.</returns>
        public static string? Decode(string code)
        {
            try
            {
                return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
