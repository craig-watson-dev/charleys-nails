namespace BeautyBooking.Data.Common.Repositories
{
    // BeautyBooking.Data.Common.Repositories\IAppRepository.cs //
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the base repository contract used throughout the application.
    ///
    /// Provides common Entity Framework database operations for querying,
    /// creating, updating, deleting, and saving entities.
    ///
    /// This repository is intentionally lightweight and streamlined for the
    /// specific needs of the BeautyBooking application.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The entity type managed by the repository.
    /// </typeparam>
    public interface IAppRepository<TEntity> : IDisposable
        where TEntity : class
    {
        /// <summary>
        /// Returns all entities with Entity Framework tracking enabled.
        ///
        /// Use this when entities may be modified and persisted back to the database.
        /// </summary>
        IQueryable<TEntity> All();

        /// <summary>
        /// Returns all entities with Entity Framework tracking disabled.
        ///
        /// Improves performance for read-only queries.
        /// </summary>
        IQueryable<TEntity> AllAsNoTracking();

        /// <summary>
        /// Adds a new entity to the database context asynchronously.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        Task AddAsync(TEntity entity);

        /// <summary>
        /// Marks an existing entity as modified.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        void Update(TEntity entity);

        /// <summary>
        /// Removes an entity from the database.
        ///
        /// For soft-deletable entities, this method may be overridden to perform
        /// a soft delete instead of a physical delete.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        void Delete(TEntity entity);

        /// <summary>
        /// Persists all pending database changes asynchronously.
        /// </summary>
        /// <returns>
        /// The number of affected database records.
        /// </returns>
        Task<int> SaveChangesAsync();
    }
}
