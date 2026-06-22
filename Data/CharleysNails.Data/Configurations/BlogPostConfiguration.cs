// Data/CharleysNails.Data/Configurations/BlogPostConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for the <see cref="BlogPost"/> entity.
    /// </summary>
    public class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<BlogPost> blogPost)
        {
            blogPost
                .HasIndex(p => p.Slug)
                .IsUnique();

            blogPost
                .HasOne(p => p.Author)
                .WithMany(u => u.BlogPosts)
                .HasForeignKey(p => p.AuthorId);
        }
    }
}
