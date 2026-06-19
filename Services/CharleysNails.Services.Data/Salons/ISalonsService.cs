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
        /// Creates a new salon.
        /// </summary>
        Task<int> AddAsync(
            string name,
            string city,
            string address,
            string imageUrl,
            string phone = "",
            string contactEmail = "");

        /// <summary>
        /// Soft-deletes the salon with the specified id.
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Gets all salons ordered by name.
        /// </summary>
        Task<IEnumerable<SalonViewModel>> GetAllAsync();

        /// <summary>
        /// Gets all salons as lightweight selection models.
        /// </summary>
        Task<IEnumerable<SalonSimpleViewModel>> GetAllSimpleAsync();

        /// <summary>
        /// Gets a filtered and paged collection of salons.
        /// </summary>
        Task<IEnumerable<SalonViewModel>> GetAllWithSortingFilteringAndPagingAsync(
            string searchString,
            int? sortId,
            int pageSize,
            int pageIndex);

        /// <summary>
        /// Gets a salon with its displayed services by id.
        /// </summary>
        Task<SalonWithServicesViewModel?> GetByIdAsync(int id);

        /// <summary>
        /// Gets a salon edit model by id.
        /// </summary>
        Task<SalonEditModel?> GetByIdForEditAsync(int id);

        /// <summary>
        /// Gets the number of salons matching the supplied filters.
        /// </summary>
        Task<int> GetCountForPaginationAsync(string searchString, int? sortId);

        /// <summary>
        /// Gets the id of the first available salon.
        /// </summary>
        Task<int?> GetSingleIdAsync();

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
