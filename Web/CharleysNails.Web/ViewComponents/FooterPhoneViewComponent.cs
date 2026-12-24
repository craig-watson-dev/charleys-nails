// Web/CharleysNails.Web/ViewComponents/FooterPhoneViewComponent.cs //

namespace CharleysNails.Web.ViewComponents
{
    using System.Threading.Tasks;

    using CharleysNails.Services.Data.Salons;
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// View component that displays the salon's phone number in the site footer.
    /// </summary>
    public class FooterPhoneViewComponent : ViewComponent
    {
        private readonly ISalonsService salonsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="FooterPhoneViewComponent"/> class.
        /// </summary>
        /// <param name="salonsService">The salons service.</param>
        public FooterPhoneViewComponent(ISalonsService salonsService)
        {
            this.salonsService = salonsService;
        }

        /// <summary>
        /// Builds the phone line, or nothing if there is no number to show.
        /// </summary>
        /// <returns>The rendered phone line.</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // The database may be what failed, so the error page must not query it again.
            if (this.HttpContext.Features.Get<IExceptionHandlerFeature>() != null)
            {
                return this.Content(string.Empty);
            }

            var phone = await this.salonsService.GetSinglePhoneAsync();

            return string.IsNullOrWhiteSpace(phone)
                ? this.Content(string.Empty)
                : this.View("Default", phone);
        }
    }
}
