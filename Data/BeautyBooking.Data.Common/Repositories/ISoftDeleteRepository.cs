namespace BeautyBooking.Data.Common.Repositories
{
    // BeautyBooking.Data.Common.Repositories\ISoftDeleteRepository.cs //
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Extends <see cref="IAppRepository{TEntity}"/> with support for
    /// soft-delete operations.
    ///
    /// Soft-deleted entities remain in the database but are excluded from
    /// normal application queries.
    ///
    /// This allows records to be restored later while preserving historical data.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The soft-deletable entity type.
    /// </typeparam>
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
        /// Retrieves a single entity by primary key, including soft-deleted records.
        /// </summary>
        /// <param name="id">
        /// The primary key value(s) of the entity.
        /// </param>
        /// <returns>
        /// The matching entity, or null if not found.
        /// </returns>
        Task<TEntity> GetByIdWithDeletedAsync(params object[] id);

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
