// CharleysNails.Data.Common.Repositories\ISoftDeleteRepository.cs //
namespace CharleysNails.Data.Repositories.Common
{
    using System.Linq;

    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Repository contract for entities that support soft deletion.
    ///
    /// The generic constraint:
    /// <code>    where TEntity : class, IDeletableEntity    </code>
    /// ensures that any entity used with this repository contains the
    /// soft-delete properties required by the implementation:
    /// <see cref="IDeletableEntity.IsDeleted"/> and
    /// <see cref="IDeletableEntity.DeletedOn"/>.
    ///
    /// This allows the repository to mark records as deleted without
    /// physically removing them from the database.
    /// </summary>
    public interface ISoftDeleteRepository<TEntity> : IAppRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        /// <summary>
        /// Returns all entities including soft-deleted records.
        ///
        /// Entity Framework tracking remains enabled.
        /// </summary>
        IQueryable<TEntity> AllWithDeleted();

        /// <summary>
        /// Returns all entities including soft-deleted records with tracking disabled.
        ///
        /// Improves performance for read-only queries.
        /// </summary>
        IQueryable<TEntity> AllAsNoTrackingWithDeleted();

        /// <summary>
        /// Permanently removes an entity from the database.
        ///
        /// This bypasses the soft-delete mechanism.
        /// </summary>
        /// <param name="entity">The entity to permanently delete.</param>
        void HardDelete(TEntity entity);

        /// <summary>
        /// Restores a previously soft-deleted entity.
        /// </summary>
        /// <param name="entity">The entity to restore.</param>
        void Restore(TEntity entity);
    }
}
