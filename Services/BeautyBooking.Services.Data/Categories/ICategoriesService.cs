namespace BeautyBooking.Services.Data.Categories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting nail service categories.
    /// </summary>
    public interface ICategoriesService
    {
        /// <summary>
        /// Returns all categories, optionally limited to a given count.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="count">Optional maximum number of categories to return.</param>
        /// <returns>A collection of projected categories.</returns>
        Task<IEnumerable<T>> GetAllAsync<T>(int? count = null);

        /// <summary>
        /// Returns a single category projected into the specified type.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="id">The category id.</param>
        /// <returns>The projected category, or null if not found.</returns>
        Task<T> GetByIdAsync<T>(int id);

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
