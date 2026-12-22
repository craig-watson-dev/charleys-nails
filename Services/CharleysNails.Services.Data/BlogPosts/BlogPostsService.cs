// Services/CharleysNails.Services.Data/BlogPosts/BlogPostsService.cs
namespace CharleysNails.Services.Data.BlogPosts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data operations for blog posts.
    /// </summary>
    public class BlogPostsService : IBlogPostsService
    {
        private readonly IDeletableEntityRepository<BlogPost> blogPostsRepository;
        private readonly ISystemClock clock;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlogPostsService"/> class.
        /// </summary>
        /// <param name="blogPostsRepository">
        /// The blog posts repository.
        /// </param>
        /// <param name="clock">
        /// The system clock abstraction for resolving the current time.
        /// </param>
        public BlogPostsService(
            IDeletableEntityRepository<BlogPost> blogPostsRepository,
            ISystemClock clock)
        {
            this.blogPostsRepository = blogPostsRepository;
            this.clock = clock;
        }

        /// <inheritdoc/>
        public async Task AddAsync(
            string title,
            string content,
            string authorId,
            string imageUrl)
        {
            var blogPost = new BlogPost
            {
                AuthorId = authorId,
                Content = content,
                ImageUrl = imageUrl,
                PublishedOn = this.clock.NowFakeUtc().UtcDateTime,
                Slug = CreateSlug(title),
                Title = title,
            };

            await this.blogPostsRepository.AddAsync(blogPost);
            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var blogPost = await this.blogPostsRepository
                .All()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (blogPost == null)
            {
                throw new InvalidOperationException(
                    $"Blog post with id '{id}' was not found.");
            }

            this.blogPostsRepository.Delete(blogPost);

            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task ChangeAvailabilityAsync(int id)
        {
            var blogPost = await this.blogPostsRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (blogPost == null)
            {
                throw new InvalidOperationException(
                    $"Blog post with id '{id}' was not found.");
            }

            if (blogPost.IsDeleted)
            {
                this.blogPostsRepository.Undelete(blogPost);
            }
            else
            {
                this.blogPostsRepository.Delete(blogPost);
            }

            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<BlogPostViewModel>> GetAllAsync(
            int? count = null)
        {
            var query = this.VisiblePosts()
                .OrderByDescending(x => x.PublishedOn)
                .ThenByDescending(x => x.Id)
                .AsQueryable();

            if (count.HasValue)
            {
                query = query.Take(count.Value);
            }

            return await BlogPostMapper
                .ProjectToViewModels(query)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<StaffBlogPostViewModel>> GetAllForStaffAsync()
            => await this.blogPostsRepository
                .AllAsNoTrackingWithDeleted()
                .OrderByDescending(x => x.PublishedOn)
                .ThenByDescending(x => x.Id)
                .Select(x => new StaffBlogPostViewModel
                {
                    Content = x.Content,
                    Id = x.Id,
                    ImageUrl = x.ImageUrl,
                    IsAvailable = !x.IsDeleted,
                    Title = x.Title,
                })
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<BlogPostViewModel>>
            GetAllWithPagingAsync(
                int? filterPostId,
                int pageSize,
                int pageIndex)
        {
            var query = this.VisiblePosts()
                .OrderByDescending(x => x.PublishedOn)
                .ThenByDescending(x => x.Id)
                .AsQueryable();

            if (filterPostId.HasValue)
            {
                query = query.Where(x => x.Id == filterPostId.Value);
            }

            var pagedQuery = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize);

            return await BlogPostMapper
                .ProjectToViewModels(pagedQuery)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<BlogPostViewModel?> GetByIdAsync(int id)
            => await BlogPostMapper
                .ProjectToViewModels(
                    this.VisiblePosts()
                        .Where(x => x.Id == id))
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<BlogPostInputModel?> GetForEditAsync(int id)
            => await this.blogPostsRepository
                .AllAsNoTrackingWithDeleted()
                .Where(x => x.Id == id)
                .Select(x => new BlogPostInputModel
                {
                    Author = x.AuthorId,
                    Content = x.Content,
                    Id = x.Id,
                    ImageUrl = x.ImageUrl,
                    Title = x.Title,
                })
                .FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task<int> GetCountForPaginationAsync(int? filterPostId)
        {
            var query = this.VisiblePosts()
                .AsQueryable();

            if (filterPostId.HasValue)
            {
                query = query.Where(x => x.Id == filterPostId.Value);
            }

            return await query.CountAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(int id, string title, string content)
        {
            var blogPost = await this.blogPostsRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (blogPost == null)
            {
                throw new InvalidOperationException(
                    $"Blog post with id '{id}' was not found.");
            }

            blogPost.Title = title;
            blogPost.Content = content;
            blogPost.Slug = CreateSlug(title);

            this.blogPostsRepository.Update(blogPost);
            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateImageAsync(int id, string imageUrl)
        {
            var blogPost = await this.blogPostsRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (blogPost == null)
            {
                throw new InvalidOperationException(
                    $"Blog post with id '{id}' was not found.");
            }

            blogPost.ImageUrl = imageUrl;

            this.blogPostsRepository.Update(blogPost);
            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <summary>
        /// Creates a URL-friendly slug from a blog post title.
        /// </summary>
        private static string CreateSlug(string title)
            => title
                .Trim()
                .ToLowerInvariant()
                .Replace(" ", "-")
                .Replace("?", string.Empty)
                .Replace(".", string.Empty)
                .Replace(",", string.Empty)
                .Replace("'", string.Empty);

        /// <summary>
        /// Gets the visible posts, including those whose author has since closed their account.
        /// The normal query filters also apply to the joined author, which would drop those posts.
        /// </summary>
        private IQueryable<BlogPost> VisiblePosts()
            => this.blogPostsRepository
                .AllAsNoTrackingWithDeleted()
                .Where(x => !x.IsDeleted);
    }
}
