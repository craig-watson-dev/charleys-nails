// Data/CharleysNails.Data/Repositories/Common/IRepository.cs
namespace CharleysNails.Data.Repositories.Common
{
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// Generic repository contract providing basic data-access operations for an entity type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type managed by this repository.</typeparam>
    public interface IRepository<TEntity>
        where TEntity : class
    {
        /// <summary>
        /// Returns all non-deleted entities as a queryable with change tracking enabled.
        /// </summary>
        /// <returns>A tracked queryable of the entity set.</returns>
        IQueryable<TEntity> All();

        /// <summary>
        /// Returns all non-deleted entities as a queryable without change tracking.
        /// </summary>
        /// <returns>An untracked queryable of the entity set, suitable for read-only queries.</returns>
        IQueryable<TEntity> AllAsNoTracking();

        /// <summary>
        /// Adds a new entity to the underlying set.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <returns>A task that represents the asynchronous add operation.</returns>
        Task AddAsync(TEntity entity);

        /// <summary>
        /// Marks an entity as modified so its changes are persisted on the next save.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(TEntity entity);

        /// <summary>
        /// Removes the given entity from the underlying set.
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
