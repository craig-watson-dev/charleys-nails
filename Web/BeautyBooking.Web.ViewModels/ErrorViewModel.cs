namespace BeautyBooking.Web.ViewModels
{
    /// <summary>
    /// View model for the generic error page, carrying the current request id for diagnostic display.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>Gets or sets the current request id or trace identifier.</summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>Gets a value indicating whether the request id should be displayed to the user.</summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
    }
}
