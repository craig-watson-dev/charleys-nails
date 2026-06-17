namespace BeautyBooking.Data.Repositories
{
    // BeautyBooking.Data.Repositories\EfAppRepository.cs //
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Generic Entity Framework Core repository implementation used throughout
    /// the BeautyBooking application.
    ///
    /// Provides centralized database access logic for querying, creating,
    /// updating, deleting, and saving entities.
    ///
    /// This repository intentionally remains lightweight and avoids unnecessary
    /// abstraction or unused enterprise boilerplate.
    /// </summary>
    /// <typeparam name="TEntity">
    /// The entity type managed by the repository.
    /// </typeparam>
    public class EfAppRepository<TEntity> : IAppRepository<TEntity>
        where TEntity : class
    {
        private bool disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="EfAppRepository{TEntity}"/> class.
        /// </summary>
        /// <param name="context">
        /// The Entity Framework database context.
        /// </param>
        public EfAppRepository(ApplicationDbContext context)
        {
            this.Context = context;
            this.DbSet = this.Context.Set<TEntity>();
        }

        /// <summary>
        /// Gets or sets the application database context.
        /// </summary>
        protected ApplicationDbContext Context { get; set; }

        /// <summary>
        /// Gets or sets the Entity Framework DbSet for the current entity type.
        /// </summary>
        protected DbSet<TEntity> DbSet { get; set; }

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> All() =>
            this.DbSet;

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> AllAsNoTracking() =>
            this.DbSet.AsNoTracking();

        /// <inheritdoc/>
        public virtual async Task AddAsync(TEntity entity) =>
            await this.DbSet.AddAsync(entity);

        /// <inheritdoc/>
        public virtual void Update(TEntity entity) =>
            this.DbSet.Update(entity);

        /// <inheritdoc/>
        public virtual void Delete(TEntity entity) =>
            this.DbSet.Remove(entity);

        /// <inheritdoc/>
        public virtual async Task<int> SaveChangesAsync() =>
            await this.Context.SaveChangesAsync();

        /// <summary>
        /// Releases managed resources used by the repository.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Performs repository cleanup and disposes the database context.
        /// </summary>
        /// <param name="disposing">
        /// True when called from Dispose(); otherwise false.
        /// </param>
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    this.Context.Dispose();
                }

                this.disposed = true;
            }
        }
    }
}