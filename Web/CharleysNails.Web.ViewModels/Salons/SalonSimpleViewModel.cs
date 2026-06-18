namespace CharleysNails.Web.ViewModels.Salons
{
    /// <summary>
    /// Lightweight salon view model used in dropdowns and simple selection lists.
    /// </summary>
    public class SalonSimpleViewModel
    {
        /// <summary>Gets or sets the unique salon id.</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the display name of the salon.</summary>
        public string Name { get; set; } = string.Empty;
    }
}
