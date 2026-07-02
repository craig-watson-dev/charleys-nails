// Services/CharleysNails.Services.Data/BlogPosts/IBlogPostsService.cs
namespace CharleysNails.Services.Data.BlogPosts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using CharleysNails.Web.ViewModels.BlogPosts;

    /// <summary>
    /// Defines blog post data operations used by the application.
    /// </summary>
    public interface IBlogPostsService
    {
        /// <summary>
        /// Creates a new blog post.
        /// </summary>
        Task AddAsync(
            string title,
            string content,
            string authorId,
            string imageUrl);

        /// <summary>
        /// Toggles whether a blog post is visible on the public blog pages.
        /// </summary>
        Task ChangeAvailabilityAsync(int id);

        /// <summary>
        /// Soft-deletes the blog post with the specified id.
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Gets all blog posts, optionally limited to a specified count.
        /// </summary>
        Task<IEnumerable<BlogPostViewModel>> GetAllAsync(int? count = null);

        /// <summary>
        /// Gets all blog posts for staff management, including removed posts.
        /// </summary>
        Task<IEnumerable<StaffBlogPostViewModel>> GetAllForStaffAsync();

        /// <summary>
        /// Gets a paged collection of blog posts.
        /// </summary>
        Task<IEnumerable<BlogPostViewModel>> GetAllWithPagingAsync(
            int? filterPostId,
            int pageSize,
            int pageIndex);

        /// <summary>
        /// Gets a single blog post by id.
        /// </summary>
        Task<BlogPostViewModel?> GetByIdAsync(int id);

        /// <summary>
        /// Gets a blog post for editing, including removed posts.
        /// </summary>
        Task<BlogPostInputModel?> GetForEditAsync(int id);

        /// <summary>
        /// Gets the number of blog posts matching the pagination filter.
        /// </summary>
        Task<int> GetCountForPaginationAsync(int? filterPostId);

        /// <summary>
        /// Updates the editable blog post fields.
        /// </summary>
        Task UpdateAsync(int id, string title, string content);

        /// <summary>
        /// Updates the blog post image URL.
        /// </summary>
        Task UpdateImageAsync(int id, string imageUrl);
    }
}
