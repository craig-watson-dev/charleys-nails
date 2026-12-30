namespace CharleysNails.Web.Controllers
{
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Services.Data.Assistant;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;

    /// <summary>
    /// Answers the "Ask our booking assistant" panel beside the booking form. It only finds times: the
    /// customer books with the booking form.
    /// </summary>
    public class BookingAssistantController : BaseController
    {
        private readonly IBookingAssistant bookingAssistant;

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingAssistantController"/> class.
        /// </summary>
        /// <param name="bookingAssistant">The assistant that answers the message.</param>
        public BookingAssistantController(IBookingAssistant bookingAssistant)
        {
            this.bookingAssistant = bookingAssistant;
        }

        /// <summary>
        /// Answers one message.
        /// </summary>
        /// <param name="message">The visitor's message.</param>
        /// <returns>
        /// JSON with the reply as plain text, and a label, booking form values and booking form
        /// address for each open time.
        /// If the assistant failed there is only the failed flag.
        /// </returns>
        [HttpPost]
        [EnableRateLimiting(RateLimitPolicies.BookingAssistant)]
        public async Task<IActionResult> Ask([Required][StringLength(BookingAssistant.MaxMessageLength)] string message)
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var result = await this.bookingAssistant.AskAsync(message, this.HttpContext.RequestAborted);

            if (result.Failed)
            {
                return this.Json(new { failed = true });
            }

            return this.Json(new
            {
                failed = false,
                reply = result.Reply,
                slots = result.Slots.Select(slot => new
                {
                    label = GetLabel(slot),
                    booking = new
                    {
                        serviceId = slot.ServiceId,
                        date = slot.Start.ToString(GlobalConstants.DateTimeFormats.DateFormat, CultureInfo.InvariantCulture),
                        time = slot.Start.ToString(GlobalConstants.DateTimeFormats.TimeFormat, CultureInfo.InvariantCulture),
                        hasNailArt = slot.HasNailArt,
                    },
                    url = this.GetBookingUrl(slot),
                }),
            });
        }

        // Such as "Gel Manicure · Saturday, 9 January 2:30 PM". The search only looks 60 days ahead,
        // so the year is left out.
        private static string GetLabel(OpenSlot slot)
            => $"{slot.ServiceName} · {slot.Start.ToString("dddd, d MMMM h:mm tt", CultureInfo.InvariantCulture)}" +
                (slot.HasNailArt ? " with nail art" : string.Empty);

        // ServicesController.Index checks these values, and sends signed-out visitors to the login page.
        private string? GetBookingUrl(OpenSlot slot)
            => this.Url.Action("Index", "Services", new
            {
                openBooking = "true",
                serviceId = slot.ServiceId,
                date = slot.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                time = slot.Start.ToString("HH:mm", CultureInfo.InvariantCulture),
                nailArt = slot.HasNailArt ? "true" : "false",
            });
    }
}
