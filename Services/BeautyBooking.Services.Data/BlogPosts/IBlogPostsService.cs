namespace BeautyBooking.Services.Data.BlogPosts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines operations for retrieving, adding, and deleting blog posts.
    /// </summary>
    public interface IBlogPostsService
    {
        /// <summary>
        /// Returns all blog posts, optionally limited to a given count, ordered by most recent.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="count">Optional maximum number of posts to return.</param>
        /// <returns>A collection of projected blog posts.</returns>
        Task<IEnumerable<T>> GetAllAsync<T>(int? count = null);

        /// <summary>
        /// Returns a paged list of blog posts, optionally filtered by id.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="sortId">Optional id to filter to a single post.</param>
        /// <param name="pageSize">Number of posts per page.</param>
        /// <param name="pageIndex">One-based page number.</param>
        /// <returns>A paged collection of projected blog posts.</returns>
        Task<IEnumerable<T>> GetAllWithPagingAsync<T>(
            int? sortId,
            int pageSize,
            int pageIndex);

        /// <summary>
        /// Returns the total number of blog posts for pagination calculations.
        /// </summary>
        /// <returns>Total blog post count.</returns>
        Task<int> GetCountForPaginationAsync();

        /// <summary>
        /// Returns a single blog post projected into the specified type.
        /// </summary>
        /// <typeparam name="T">The view model type to project into.</typeparam>
        /// <param name="id">The blog post id.</param>
        /// <returns>The projected blog post, or null if not found.</returns>
        Task<T> GetByIdAsync<T>(int id);

        /// <summary>
        /// Creates and persists a new blog post.
        /// </summary>
        /// <param name="title">The post title.</param>
        /// <param name="content">The post body content.</param>
        /// <param name="author">The author's name.</param>
        /// <param name="imageUrl">URL of the header image.</param>
        Task AddAsync(string title, string content, string author, string imageUrl);

        /// <summary>
        /// Soft-deletes the blog post with the given id.
        /// </summary>
        /// <param name="id">The blog post id.</param>
        Task DeleteAsync(int id);
    }
}
