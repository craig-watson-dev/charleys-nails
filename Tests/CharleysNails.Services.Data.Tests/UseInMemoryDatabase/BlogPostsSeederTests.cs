namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// Tests the sample blog posts using EF InMemory.
    /// </summary>
    public class BlogPostsSeederTests : BaseServiceTests
    {
        // At this time it is already 2 July in UTC, but still 8:30 PM on 1 July in Pacific time.
        [Fact]
        public async Task PublishDatesShouldBeInPacificTime()
        {
            this.DbContext.Users.Add(new ApplicationUser { Email = "admin@example.com", UserName = "admin@example.com" });
            await this.DbContext.SaveChangesAsync();
            using var provider = new ServiceCollection()
                .AddSingleton<TimeProvider>(new FixedTime(new DateTimeOffset(2026, 7, 2, 3, 30, 0, TimeSpan.Zero)))
                .BuildServiceProvider();

            await new BlogPostsSeeder().SeedAsync(this.DbContext, provider);
            await this.DbContext.SaveChangesAsync();

            var dates = await this.DbContext.BlogPosts.Select(x => x.PublishedOn).ToListAsync();
            Assert.Equal(new DateTime(2026, 6, 29, 20, 30, 0), dates.Max());
            Assert.Equal(new DateTime(2026, 6, 24, 20, 30, 0), dates.Min());
        }

        private sealed class FixedTime(DateTimeOffset now) : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => now;
        }
    }
}
