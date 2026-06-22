// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/BlogPostsServiceTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.BlogPosts;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Tests blog post service behavior using EF InMemory.
    /// </summary>
    public class BlogPostsServiceTests : BaseServiceTests
    {
        private IBlogPostsService Service =>
            this.ServiceProvider.GetRequiredService<IBlogPostsService>();

        /*
         * These tests verify blog post read/count behavior.
         * Pagination counts should exclude soft-deleted records.
         */

        [Fact]
        public async Task GetCountForPaginationAsyncShouldReturnCorrectCount()
        {
            await this.CreateBlogPostAsync();
            await this.CreateBlogPostAsync();
            await this.CreateBlogPostAsync();

            var expected = await this.DbContext.BlogPosts
                .Where(x => !x.IsDeleted)
                .CountAsync();

            var actual = await this.Service.GetCountForPaginationAsync(null);

            Assert.Equal(expected, actual);
        }

        /*
         * These tests verify blog post command behavior.
         * The service should correctly create and soft-delete blog posts.
         */

        [Fact]
        public async Task AddAsyncShouldAddCorrectly()
        {
            await this.CreateBlogPostAsync();

            var title = "New Blog Post";
            var content = "This is the body content for a new test blog post.";
            var authorId = "test-author-id";
            var imageUrl = "/images/blog/test-post.jpg";

            await this.Service.AddAsync(title, content, authorId, imageUrl);

            var blogPostsCount = await this.DbContext.BlogPosts.CountAsync();

            Assert.Equal(2, blogPostsCount);
        }

        [Fact]
        public async Task DeleteAsyncShouldDeleteCorrectly()
        {
            var blogPost = await this.CreateBlogPostAsync();

            await this.Service.DeleteAsync(blogPost.Id);

            var activeBlogPostsCount = await this.DbContext.BlogPosts
                .Where(x => !x.IsDeleted)
                .CountAsync();

            var deletedBlogPost = await this.DbContext.BlogPosts
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == blogPost.Id);

            Assert.Equal(0, activeBlogPostsCount);
            Assert.NotNull(deletedBlogPost);
            Assert.True(deletedBlogPost.IsDeleted);
        }

        /*
         * Test helper for creating valid blog post records.
         */

        private async Task<BlogPost> CreateBlogPostAsync()
        {
            var blogPost = new BlogPost
            {
                Title = "Test Blog Post",
                Slug = "test-blog-post",
                Content = "This is test blog post content.",
                AuthorId = "test-author-id",
                ImageUrl = "/images/blog/test-blog-post.jpg",
            };

            await this.DbContext.BlogPosts.AddAsync(blogPost);
            await this.DbContext.SaveChangesAsync();

            this.DbContext.Entry(blogPost).State = EntityState.Detached;

            return blogPost;
        }
    }
}
