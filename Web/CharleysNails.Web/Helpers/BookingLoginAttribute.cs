// Web/CharleysNails.Web/Helpers/BookingLoginAttribute.cs
namespace CharleysNails.Web.Helpers
{
    using System;
    using System.Globalization;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Used instead of Authorize on the booking form's action. A signed-out visitor goes to the login
    /// page, and then back to the booking form with the same choices. Authorize would return them to the
    /// action itself, which only accepts a submitted form. It runs before the antiforgery check, so it
    /// also helps someone whose login ended while the form was open.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class BookingLoginAttribute : Attribute, IAsyncAuthorizationFilter
    {
        /// <inheritdoc/>
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.HttpContext.User.Identity?.IsAuthenticated == true)
            {
                return;
            }

            var request = context.HttpContext.Request;
            var form = request.HasFormContentType ? await request.ReadFormAsync() : FormCollection.Empty;
            var url = context.HttpContext.RequestServices.GetRequiredService<IUrlHelperFactory>().GetUrlHelper(context);

            context.Result = new ChallengeResult(new AuthenticationProperties
            {
                RedirectUri = url.Action("Index", "Services", GetChoices(form)),
            });
        }

        // The same address as the assistant's links. ServicesController.Index checks the values, so
        // here they only need the right format. One that does not have it is left out.
        private static object GetChoices(IFormCollection form)
        {
            var culture = CultureInfo.InvariantCulture;
            var hasService = int.TryParse(form[nameof(AppointmentInputModel.ServiceId)], NumberStyles.None, culture, out var serviceId);
            var hasDate = DateOnly.TryParseExact(
                form[nameof(AppointmentInputModel.Date)], GlobalConstants.DateTimeFormats.DateFormat, culture, DateTimeStyles.None, out var date);
            var hasTime = TimeOnly.TryParseExact(
                form[nameof(AppointmentInputModel.Time)], GlobalConstants.DateTimeFormats.TimeFormat, culture, DateTimeStyles.None, out var time);

            return new
            {
                openBooking = "true",
                serviceId = hasService ? serviceId : (int?)null,
                date = hasDate ? date.ToString("yyyy-MM-dd", culture) : null,
                time = hasTime ? time.ToString("HH:mm", culture) : null,
                nailArt = form[nameof(AppointmentInputModel.HasNailArt)] == "true" ? "true" : "false",
            };
        }
    }
}
