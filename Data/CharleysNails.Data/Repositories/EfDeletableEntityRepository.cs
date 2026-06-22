// Data/CharleysNails.Data/Repositories/EfDeletableEntityRepository.cs
namespace CharleysNails.Data.Repositories
{
    using System;
    using System.Linq;

    using CharleysNails.Data.Models.Common;
    using CharleysNails.Data.Repositories.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// EF Core repository for entities that support soft-delete via <see cref="IDeletableEntity"/>.
    /// Standard queries exclude soft-deleted records through the context's global query filter;
    /// this repository adds operations to include deleted records, hard-delete, and undelete.
    /// </summary>
    /// <typeparam name="TEntity">The soft-deletable entity type.</typeparam>
    public class EfDeletableEntityRepository<TEntity> : EfRepository<TEntity>, IDeletableEntityRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EfDeletableEntityRepository{TEntity}"/> class.
        /// </summary>
        /// <param name="context">The application database context to use.</param>
        public EfDeletableEntityRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        /// <inheritdoc/>
        public IQueryable<TEntity> AllWithDeleted() => this.All().IgnoreQueryFilters();

        /// <inheritdoc/>
        public IQueryable<TEntity> AllAsNoTrackingWithDeleted() => this.AllAsNoTracking().IgnoreQueryFilters();

        /// <inheritdoc/>
        public void HardDelete(TEntity entity) => base.Delete(entity);

        /// <inheritdoc/>
        public void Undelete(TEntity entity)
        {
            entity.IsDeleted = false;
            entity.DeletedOn = null;
            this.Update(entity);
        }

        /// <summary>
        /// Soft-deletes the entity by setting <see cref="IDeletableEntity.IsDeleted"/> and recording the deletion timestamp.
        /// </summary>
        /// <param name="entity">The entity to soft-delete.</param>
        public override void Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            entity.DeletedOn = DateTime.UtcNow;
            this.Update(entity);
        }
    }
}
