// Web/CharleysNails.Web/Demo/DemoReadOnlyFilter.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Seeding;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;

    /// <summary>
    /// Stops the public demo accounts doing anything destructive, and tells the visitor why.
    /// Everyone else, including the owner's administrator account, passes straight through.
    /// Registered globally in demo mode; runs after authorization and antiforgery checks.
    /// </summary>
    public class DemoReadOnlyFilter : IAsyncResourceFilter
    {
        private const string ManagePagesPrefix = "/Account/Manage/";

        // Account pages a demo account may post to. All others change how the account signs in
        // or delete it, so a page added later is blocked until it is listed here.
        private static readonly string[] AllowedManagePages =
        {
            ManagePagesPrefix + "Index",
            ManagePagesPrefix + "DownloadPersonalData",
            ManagePagesPrefix + "TwoFactorAuthentication", // only forgets the current browser
        };

        // Pages for setting up or changing two-factor authentication, which demo accounts cannot
        // do. Most of them fail or make no sense unless it is on.
        private static readonly string[] TwoFactorPages =
        {
            ManagePagesPrefix + "EnableAuthenticator",
            ManagePagesPrefix + "Disable2fa",
            ManagePagesPrefix + "ResetAuthenticator",
            ManagePagesPrefix + "GenerateRecoveryCodes",
            ManagePagesPrefix + "ShowRecoveryCodes",
        };

        private readonly ITempDataDictionaryFactory tempDataFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoReadOnlyFilter"/> class.
        /// </summary>
        /// <param name="tempDataFactory">Used to show the message on the next page.</param>
        public DemoReadOnlyFilter(ITempDataDictionaryFactory tempDataFactory)
        {
            this.tempDataFactory = tempDataFactory;
        }

        /// <inheritdoc/>
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            var request = context.HttpContext.Request;

            if (!SeedAccounts.IsDemoAccount(context.HttpContext.User.Identity?.Name))
            {
                await next();
                return;
            }

            if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
            {
                if (IsTwoFactorPage(context))
                {
                    // The overview page shows the message itself.
                    context.Result = new RedirectToPageResult(ManagePagesPrefix + "TwoFactorAuthentication", new { area = "Identity" });
                    return;
                }

                await next();
                return;
            }

            if (IsAction(context, "SalonServices", "ToggleService") ||
                IsAction(context, "Blogs", "ToggleBlog"))
            {
                // These buttons call the server from script, so a redirect would not be seen.
                context.Result = new JsonResult(new { success = false, message = DemoOptions.BlockedMessage });
                return;
            }

            if (IsValue(context, "area", "Administration"))
            {
                this.SetMessage(context.HttpContext);
                context.Result = new RedirectToActionResult("Index", "Roles", new { area = "Administration" });
                return;
            }

            if (IsBlockedAccountPage(context))
            {
                // Not back to the same page: some two-factor pages fail unless it is set up.
                this.SetMessage(context.HttpContext);
                context.Result = new RedirectToPageResult(ManagePagesPrefix + "Index", new { area = "Identity" });
                return;
            }

            // Salon details, such as the phone number in the footer, are shown to every visitor.
            if (IsAction(context, "Salons", "Edit") || await HasUploadAsync(request))
            {
                // Each of these forms is shown by a GET to the address it posts to.
                this.SetMessage(context.HttpContext);
                context.Result = new LocalRedirectResult(request.PathBase + request.Path + request.QueryString);
                return;
            }

            await next();
        }

        private static bool IsBlockedAccountPage(ResourceExecutingContext context)
            => context.RouteData.Values["page"] is string page
                && page.StartsWith(ManagePagesPrefix, StringComparison.OrdinalIgnoreCase)
                && !AllowedManagePages.Contains(page, StringComparer.OrdinalIgnoreCase);

        private static bool IsTwoFactorPage(ResourceExecutingContext context)
            => TwoFactorPages.Contains(context.RouteData.Values["page"] as string, StringComparer.OrdinalIgnoreCase);

        private static async Task<bool> HasUploadAsync(HttpRequest request)
            => request.HasFormContentType
                && (await request.ReadFormAsync()).Files.Any(x => x.Length > 0);

        private static bool IsAction(ResourceExecutingContext context, string controller, string action)
            => IsValue(context, "controller", controller) && IsValue(context, "action", action);

        private static bool IsValue(ResourceExecutingContext context, string key, string value)
            => string.Equals(context.RouteData.Values[key] as string, value, StringComparison.OrdinalIgnoreCase);

        private void SetMessage(HttpContext httpContext)
            => this.tempDataFactory.GetTempData(httpContext)["Fail"] = DemoOptions.BlockedMessage;
    }
}
