namespace BeautyBooking.Data.Repositories
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Generic EF Core repository providing basic CRUD operations for any entity type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type managed by this repository.</typeparam>
    public class EfRepository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        /// <summary>
        /// Initializes a new instance of <see cref="EfRepository{TEntity}"/>.
        /// </summary>
        /// <param name="context">The database context to use.</param>
        public EfRepository(ApplicationDbContext context)
        {
            this.Context = context ?? throw new ArgumentNullException(nameof(context));
            this.DbSet = this.Context.Set<TEntity>();
        }

        /// <summary>Gets or sets the EF Core DbSet for <typeparamref name="TEntity"/>.</summary>
        protected DbSet<TEntity> DbSet { get; set; }

        /// <summary>Gets or sets the underlying application database context.</summary>
        protected ApplicationDbContext Context { get; set; }

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> All() => this.DbSet;

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> AllAsNoTracking() => this.DbSet.AsNoTracking();

        /// <inheritdoc/>
        public virtual Task AddAsync(TEntity entity) => this.DbSet.AddAsync(entity).AsTask();

        /// <inheritdoc/>
        public virtual void Update(TEntity entity)
        {
            var entry = this.Context.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                this.DbSet.Attach(entity);
            }

            entry.State = EntityState.Modified;
        }

        /// <inheritdoc/>
        public virtual void Delete(TEntity entity) => this.DbSet.Remove(entity);

        /// <inheritdoc/>
        public Task<int> SaveChangesAsync() => this.Context.SaveChangesAsync();

        /// <inheritdoc/>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Releases the managed context when <paramref name="disposing"/> is <c>true</c>.
        /// </summary>
        /// <param name="disposing">Whether managed resources should be released.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Context?.Dispose();
            }
        }
    }
}
