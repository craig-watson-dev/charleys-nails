// Web/CharleysNails.Web.ViewModels/ErrorViewModel.cs
namespace CharleysNails.Web.ViewModels
{
    /// <summary>
    /// View model containing error page diagnostic information.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Gets or sets the current request or trace identifier.
        /// </summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether the request id should be displayed.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrWhiteSpace(this.RequestId);
    }
}
