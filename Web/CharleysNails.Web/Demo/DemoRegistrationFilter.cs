// Web/CharleysNails.Web/Demo/DemoRegistrationFilter.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Linq;

    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;

    /// <summary>
    /// Turns off sign-up in demo mode. Other visitors can see customer details through the
    /// shared Manager and Demo Admin accounts, so the demo must not collect real ones.
    /// </summary>
    public class DemoRegistrationFilter : IResourceFilter
    {
        private static readonly string[] SignUpPages =
        {
            "/Account/Register",
            "/Account/RegisterConfirmation",
            "/Account/ExternalLogin",
        };

        private readonly ITempDataDictionaryFactory tempDataFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DemoRegistrationFilter"/> class.
        /// </summary>
        /// <param name="tempDataFactory">Used to show the message on the login page.</param>
        public DemoRegistrationFilter(ITempDataDictionaryFactory tempDataFactory)
        {
            this.tempDataFactory = tempDataFactory;
        }

        /// <inheritdoc/>
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            if (context.RouteData.Values["page"] is string page &&
                SignUpPages.Contains(page, StringComparer.OrdinalIgnoreCase))
            {
                this.tempDataFactory.GetTempData(context.HttpContext)["Info"] =
                    "Registration is off in the demo. Please use one of the demo accounts.";
                context.Result = new RedirectToPageResult("/Account/Login", new { area = "Identity" });
            }
        }

        /// <inheritdoc/>
        public void OnResourceExecuted(ResourceExecutedContext context)
        {
        }
    }
}
