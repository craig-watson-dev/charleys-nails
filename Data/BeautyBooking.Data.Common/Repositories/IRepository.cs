namespace BeautyBooking.Data.Common.Repositories
{
    // BeautyBooking.Data.Common\Repositories\IRepository.cs //
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// Generic repository interface providing basic CRUD operations for an entity type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type managed by this repository.</typeparam>
    public interface IRepository<TEntity> : IDisposable
        where TEntity : class
    {
        /// <summary>Returns a queryable set of all non-deleted entities with change tracking enabled.</summary>
        IQueryable<TEntity> All();

        /// <summary>Returns a queryable set of all non-deleted entities without change tracking.</summary>
        IQueryable<TEntity> AllAsNoTracking();

        /// <summary>
        /// Adds a new entity to the repository asynchronously.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        Task AddAsync(TEntity entity);

        /// <summary>
        /// Marks an entity as modified so its changes are persisted on the next save.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(TEntity entity);

        /// <summary>
        /// Soft-deletes the given entity.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        void Delete(TEntity entity);

        /// <summary>
        /// Persists all pending changes to the database.
        /// </summary>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync();
    }
}
