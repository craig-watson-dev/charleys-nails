namespace CharleysNails.Services.Data.BlogPosts
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Mapping.Mappers;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for blog posts.
    /// </summary>
    public class BlogPostsService : IBlogPostsService
    {
        private readonly IDeletableEntityRepository<BlogPost> blogPostsRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="BlogPostsService"/>.
        /// </summary>
        /// <param name="blogPostsRepository">The repository used to access blog post data.</param>
        public BlogPostsService(IDeletableEntityRepository<BlogPost> blogPostsRepository)
        {
            this.blogPostsRepository = blogPostsRepository;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<BlogPostViewModel>> GetAllAsync(int? count = null)
        {
            IQueryable<BlogPost> query =
                this.blogPostsRepository
                .All()
                .OrderByDescending(x => x.CreatedOn);
            if (count.HasValue)
            {
                query = query.Take(count.Value);
            }

            return await BlogPostMapper.ProjectToViewModels(query).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<BlogPostViewModel>> GetAllWithPagingAsync(
            int? filterPostId,
            int pageSize,
            int pageIndex)
        {
            IQueryable<BlogPost> query =
                this.blogPostsRepository
                .AllAsNoTracking()
                .OrderByDescending(x => x.CreatedOn);

            if (filterPostId != null)
            {
                query = query.Where(x => x.Id == filterPostId);
            }

            return await BlogPostMapper.ProjectToViewModels(
                query.Skip((pageIndex - 1) * pageSize).Take(pageSize)).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> GetCountForPaginationAsync(int? filterPostId)
        {
            IQueryable<BlogPost> query = this.blogPostsRepository.AllAsNoTracking();
            if (filterPostId != null)
            {
                query = query.Where(x => x.Id == filterPostId);
            }

            return await query.CountAsync();
        }

        /// <inheritdoc/>
        public async Task<BlogPostViewModel> GetByIdAsync(int id) =>
            await BlogPostMapper.ProjectToViewModels(
                this.blogPostsRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task AddAsync(string title, string content, string author, string imageUrl)
        {
            await this.blogPostsRepository.AddAsync(new BlogPost
            {
                Title = title,
                Content = content,
                Author = author,
                ImageUrl = imageUrl,
            });
            await this.blogPostsRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var blogPost =
                await this.blogPostsRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            this.blogPostsRepository.Delete(blogPost);
            await this.blogPostsRepository.SaveChangesAsync();
        }
    }
}
