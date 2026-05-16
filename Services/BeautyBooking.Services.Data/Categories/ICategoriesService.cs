namespace BeautyBooking.Services.Data.Categories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using BeautyBooking.Web.ViewModels.Categories;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;
    using BeautyBooking.Web.ViewModels.Home;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting nail service categories.
    /// </summary>
    public interface ICategoriesService
    {
        /// <summary>
        /// Returns all categories as <see cref="CategoryViewModel"/>, optionally limited to a given count.
        /// </summary>
        /// <param name="count">Optional maximum number of categories to return.</param>
        /// <returns>A collection of projected categories.</returns>
        Task<IEnumerable<CategoryViewModel>> GetAllAsync(int? count = null);

        /// <summary>
        /// Returns all categories as <see cref="CategorySimpleViewModel"/> for filter lists.
        /// </summary>
        /// <returns>A collection of simple category projections.</returns>
        Task<IEnumerable<CategorySimpleViewModel>> GetAllSimpleAsync();

        /// <summary>
        /// Returns all categories as <see cref="IndexCategoryViewModel"/> for the home page showcase.
        /// </summary>
        /// <param name="count">Optional maximum number of categories to return.</param>
        /// <returns>A collection of index category projections.</returns>
        Task<IEnumerable<IndexCategoryViewModel>> GetAllForIndexAsync(int? count = null);

        /// <summary>
        /// Returns all categories as <see cref="CategorySelectListViewModel"/> for HTML select lists.
        /// </summary>
        /// <returns>A collection of select list category projections.</returns>
        Task<IEnumerable<CategorySelectListViewModel>> GetAllForSelectAsync();

        /// <summary>
        /// Returns a single category projected as <see cref="CategorySimpleViewModel"/>.
        /// </summary>
        /// <param name="id">The category id.</param>
        /// <returns>The projected category, or null if not found.</returns>
        Task<CategorySimpleViewModel> GetByIdAsync(int id);

        /// <summary>
        /// Creates and persists a new category.
        /// </summary>
        /// <param name="name">The category name.</param>
        /// <param name="description">A description of the category.</param>
        /// <param name="imageUrl">URL of the category image.</param>
        Task AddAsync(string name, string description, string imageUrl);

        /// <summary>
        /// Soft-deletes the category with the given id.
        /// </summary>
        /// <param name="id">The category id.</param>
        Task DeleteAsync(int id);
    }
}