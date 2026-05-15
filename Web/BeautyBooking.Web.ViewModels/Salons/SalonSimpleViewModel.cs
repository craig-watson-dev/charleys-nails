namespace BeautyBooking.Web.ViewModels.Salons
{
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping;

    /// <summary>
    /// Lightweight salon view model used in dropdowns and simple selection lists.
    /// </summary>
    public class SalonSimpleViewModel : IMapFrom<Salon>
    {
        /// <summary>Gets or sets the unique salon id.</summary>
        public string Id { get; set; }

        /// <summary>Gets or sets the display name of the salon.</summary>
        public string Name { get; set; }
    }
}
