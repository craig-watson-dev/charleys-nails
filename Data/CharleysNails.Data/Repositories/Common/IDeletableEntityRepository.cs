// Data/CharleysNails.Data/Repositories/Common/IDeletableEntityRepository.cs
namespace CharleysNails.Data.Repositories.Common
{
    using System.Linq;

    using CharleysNails.Data.Models.Common;

    /// <summary>
    /// Extends <see cref="IRepository{TEntity}"/> with operations for soft-deletable entities,
    /// including querying deleted records, permanently hard-deleting, and restoring them.
    /// </summary>
    /// <typeparam name="TEntity">The soft-deletable entity type.</typeparam>
    public interface IDeletableEntityRepository<TEntity> : IRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        /// <summary>
        /// Returns all entities including soft-deleted ones, with change tracking enabled.
        /// </summary>
        /// <returns>A tracked queryable of the entity set, ignoring the soft-delete filter.</returns>
        IQueryable<TEntity> AllWithDeleted();

        /// <summary>
        /// Returns all entities including soft-deleted ones, without change tracking.
        /// </summary>
        /// <returns>An untracked queryable of the entity set, ignoring the soft-delete filter.</returns>
        IQueryable<TEntity> AllAsNoTrackingWithDeleted();

        /// <summary>
        /// Permanently removes the entity from the database, bypassing soft deletion.
        /// </summary>
        /// <param name="entity">The entity to hard-delete.</param>
        void HardDelete(TEntity entity);

        /// <summary>
        /// Restores a previously soft-deleted entity by clearing its deletion flags.
        /// </summary>
        /// <param name="entity">The entity to restore.</param>
        void Undelete(TEntity entity);
    }
}
