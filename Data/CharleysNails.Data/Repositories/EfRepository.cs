// Data/CharleysNails.Data/Repositories/EfRepository.cs
namespace CharleysNails.Data.Repositories
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Repositories.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Generic EF Core repository providing basic data-access operations for any entity type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type managed by this repository.</typeparam>
    public class EfRepository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EfRepository{TEntity}"/> class.
        /// </summary>
        /// <param name="context">The application database context to use.</param>
        public EfRepository(ApplicationDbContext context)
        {
            this.Context = context ?? throw new ArgumentNullException(nameof(context));
            this.DbSet = this.Context.Set<TEntity>();
        }

        /// <summary>
        /// Gets the EF Core set for <typeparamref name="TEntity"/>.
        /// </summary>
        protected DbSet<TEntity> DbSet { get; }

        /// <summary>
        /// Gets the underlying application database context.
        /// </summary>
        protected ApplicationDbContext Context { get; }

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
    }
}
