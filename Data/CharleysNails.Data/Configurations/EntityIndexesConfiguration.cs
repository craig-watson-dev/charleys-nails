// Data/CharleysNails.Data/Configurations/EntityIndexesConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using System.Linq;

    using CharleysNails.Data.Models.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Centralizes the application's database index strategy.
    /// </summary>
    /// <remarks>
    /// Indexing policy for this schema:
    /// <list type="bullet">
    /// <item>Foreign-key columns are indexed automatically by EF Core convention; they are not declared here.</item>
    /// <item>Unique constraints (e.g. one rating per appointment, unique blog-post slug) are declared in each entity's own configuration class.</item>
    /// <item><see cref="IDeletableEntity.IsDeleted"/> is indexed on every soft-deletable entity (below), because the global soft-delete query filter applies an <c>IsDeleted = 0</c> predicate to every query; without this index those filters would force full table scans.</item>
    /// <item>Other columns are deliberately left unindexed. Performance indexes are added only when a real query demonstrates a need, since every index adds write and storage cost.</item>
    /// </list>
    /// </remarks>
    internal static class EntityIndexesConfiguration
    {
        /// <summary>
        /// Applies the <c>IsDeleted</c> index to all entity types that implement <see cref="IDeletableEntity"/>.
        /// </summary>
        /// <param name="modelBuilder">The EF Core model builder.</param>
        public static void Configure(ModelBuilder modelBuilder)
        {
            // IDeletableEntity.IsDeleted index
            var deletableEntityTypes = modelBuilder.Model
                .GetEntityTypes()
                .Where(et => et.ClrType != null && typeof(IDeletableEntity).IsAssignableFrom(et.ClrType));

            foreach (var deletableEntityType in deletableEntityTypes)
            {
                modelBuilder.Entity(deletableEntityType.ClrType).HasIndex(nameof(IDeletableEntity.IsDeleted));
            }
        }
    }
}
