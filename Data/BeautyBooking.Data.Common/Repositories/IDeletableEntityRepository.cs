namespace BeautyBooking.Data.Common.Repositories
{
    // BeautyBooking.Data.Common.Repositories.IDeletableEntityRepository.cs//
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Models;

    /// <summary>
    /// Extends <see cref="IRepository{TEntity}"/> with operations for soft-deletable entities,
    /// including the ability to query, hard-delete, and restore deleted records.
    /// </summary>
    /// <typeparam name="TEntity">The soft-deletable entity type.</typeparam>
    public interface IDeletableEntityRepository<TEntity> : IRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        /// <summary>Returns a queryable set of all entities including soft-deleted ones, with change tracking.</summary>
        IQueryable<TEntity> AllWithDeleted();

        /// <summary>Returns a queryable set of all entities including soft-deleted ones, without change tracking.</summary>
        IQueryable<TEntity> AllAsNoTrackingWithDeleted();

        /// <summary>
        /// Retrieves an entity by its primary key, including soft-deleted records.
        /// </summary>
        /// <param name="id">The primary key value(s) to search for.</param>
        /// <returns>The matching entity, or null if not found.</returns>
        Task<TEntity> GetByIdWithDeletedAsync(params object[] id);

        /// <summary>
        /// Permanently removes the entity from the database (bypasses soft deletion).
        /// </summary>
        /// <param name="entity">The entity to hard-delete.</param>
        void HardDelete(TEntity entity);

        /// <summary>
        /// Restores a previously soft-deleted entity.
        /// </summary>
        /// <param name="entity">The entity to restore.</param>
        void Undelete(TEntity entity);
    }
}
