// Services/CharleysNails.Services.Data/Salons/ISalonsService.cs
namespace CharleysNails.Services.Data.Salons
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Web.ViewModels.Salons;

    /// <summary>
    /// Defines salon data operations used by the application.
    /// </summary>
    public interface ISalonsService
    {
        /// <summary>
        /// Gets all salons as lightweight selection models.
        /// </summary>
        Task<IEnumerable<SalonSimpleViewModel>> GetAllSimpleAsync();

        /// <summary>
        /// Gets a salon with its displayed services by id.
        /// </summary>
        Task<SalonWithServicesViewModel?> GetByIdAsync(int id);

        /// <summary>
        /// Gets a salon edit model by id.
        /// </summary>
        Task<SalonEditModel?> GetByIdForEditAsync(int id);

        /// <summary>
        /// Gets the id of the single salon, if one exists.
        /// </summary>
        Task<int?> GetSingleIdAsync();

        /// <summary>
        /// Gets the phone number of the single salon, if one exists.
        /// </summary>
        Task<string?> GetSinglePhoneAsync();

        /// <summary>
        /// Updates an existing salon.
        /// </summary>
        Task UpdateAsync(
            int id,
            string name,
            string city,
            string address,
            string phone,
            string contactEmail,
            string? imageUrl = null);
    }
}
