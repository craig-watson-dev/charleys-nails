namespace BeautyBooking.Data
{
    using System.Linq;

    using BeautyBooking.Data.Common.Models;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Adds a database index on <see cref="IDeletableEntity.IsDeleted"/> for every soft-deletable entity type,
    /// so that the global query filter does not require a full table scan.
    /// </summary>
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
