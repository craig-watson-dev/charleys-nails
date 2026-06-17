namespace BeautyBooking.Services.Data.Salons
{
    // BeautyBooking.Services.Data.Salons.ISalonsService.cs//
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using BeautyBooking.Web.ViewModels.Salons;

    /// <summary>
    /// Defines operations for retrieving, adding, deleting, and rating salons.
    /// </summary>
    public interface ISalonsService
    {
        /// <summary>
        /// Returns all salons as <see cref="SalonViewModel"/> ordered alphabetically by name.
        /// </summary>
        /// <returns>A collection of projected salons.</returns>
        Task<IEnumerable<SalonViewModel>> GetAllAsync();

        Task<IEnumerable<SalonViewModel>> GetAllByUserAsync(string userId);

        /// <summary>
        /// Returns all salons as <see cref="SalonSimpleViewModel"/> for dropdown lists.
        /// </summary>
        /// <returns>A collection of simple salon projections.</returns>
        Task<IEnumerable<SalonSimpleViewModel>> GetAllSimpleAsync();

        /// <summary>
        /// Returns a filtered, sorted, and paged list of salons as <see cref="SalonViewModel"/>.
        /// </summary>
        /// <param name="searchString">Optional name search filter.</param>
        /// <param name="sortId">Optional id to filter by.</param>
        /// <param name="pageSize">Number of salons per page.</param>
        /// <param name="pageIndex">One-based page number.</param>
        /// <returns>A paged, filtered collection of projected salons.</returns>
        Task<IEnumerable<SalonViewModel>> GetAllWithSortingFilteringAndPagingAsync(
            string searchString,
            int? sortId,
            int pageSize,
            int pageIndex);

        /// <summary>
        /// Returns the total number of salons matching the given filters for pagination.
        /// </summary>
        /// <param name="searchString">Optional name search filter.</param>
        /// <param name="sortId">Optional id to filter by.</param>
        /// <returns>The count of matching salons.</returns>
        Task<int> GetCountForPaginationAsync(string searchString, int? sortId);

        /// <summary>
        /// Returns a single salon projected as <see cref="SalonWithServicesViewModel"/>.
        /// </summary>
        /// <param name="id">The salon id.</param>
        /// <returns>The projected salon, or null if not found.</returns>
        Task<SalonWithServicesViewModel> GetByIdAsync(string id);

        /// <summary>
        /// Returns the id of the single salon, or null if no salons exist.
        /// </summary>
        /// <returns>The salon id, or null.</returns>
        Task<string?> GetSingleIdAsync();

        /// <summary>
        /// Creates and persists a new salon with a generated GUID id, returning that id.
        /// </summary>
        /// <param name="name">The salon name.</param>
        /// <param name="cityId">The id of the city the salon is located in.</param>
        /// <param name="address">The street address.</param>
        /// <param name="imageUrl">URL of the salon image.</param>
        /// <returns>The id of the newly created salon.</returns>
        Task<string> AddAsync(string name, string city, string address, string imageUrl, string phone = null, string contactEmail = null);

        /// <summary>
        /// Soft-deletes the salon with the given id.
        /// </summary>
        /// <param name="id">The salon id.</param>
        Task DeleteAsync(string id);

        /// <summary>
        /// Updates the salon's cumulative rating with a new vote.
        /// </summary>
        /// <param name="id">The salon id.</param>
        /// <param name="rateValue">The rating value submitted by the user.</param>
        Task RateSalonAsync(string id, int rateValue);

        /// <summary>
        /// Returns true if the salon with the given id is owned by the specified user.
        /// </summary>
        /// <param name="id">The salon id.</param>
        /// <param name="ownerId">The user id to check against the salon's OwnerId.</param>
        Task<bool> IsOwnedByAsync(string id, string ownerId);

        /// <summary>
        /// Returns a salon projected as <see cref="SalonEditModel"/> for the edit form.
        /// </summary>
        Task<BeautyBooking.Web.ViewModels.Salons.SalonEditModel> GetByIdForEditAsync(string id);

        /// <summary>
        /// Updates the editable fields of an existing salon. Pass a non-null <paramref name="imageUrl"/> to
        /// replace the stored image; omit or pass null to leave the current image unchanged.
        /// </summary>
        Task UpdateAsync(string id, string name, string city, string address, string phone, string contactEmail, string imageUrl = null);
    }
}