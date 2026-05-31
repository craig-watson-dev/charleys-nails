namespace BeautyBooking.Web.ViewModels.Salons
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Form input model for editing an existing salon's contact details.
    /// </summary>
    public class SalonEditModel
    {
        /// <summary>Gets or sets the salon id.</summary>
        public string Id { get; set; }

        /// <summary>Gets or sets the salon name.</summary>
        public string Name { get; set; }

        /// <summary>Gets or sets the city.</summary>
        [MaxLength(100)]
        public string City { get; set; }

        /// <summary>Gets or sets the street address.</summary>
        public string Address { get; set; }

        /// <summary>Gets or sets the phone number for the salon.</summary>
        [MaxLength(20)]
        public string Phone { get; set; }

        /// <summary>Gets or sets the contact email for the salon.</summary>
        [MaxLength(100)]
        public string ContactEmail { get; set; }
    }
}
