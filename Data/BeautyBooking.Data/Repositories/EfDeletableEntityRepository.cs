namespace BeautyBooking.Data.Repositories
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Models;
    using BeautyBooking.Data.Common.Repositories;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// EF Core repository for entities that support soft-delete via <see cref="IDeletableEntity"/>.
    /// All standard queries exclude soft-deleted records; hard-delete and undelete operations are also provided.
    /// </summary>
    /// <typeparam name="TEntity">The soft-deletable entity type.</typeparam>
    public class EfDeletableEntityRepository<TEntity> : EfRepository<TEntity>, IDeletableEntityRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        /// <summary>
        /// Initializes a new instance of <see cref="EfDeletableEntityRepository{TEntity}"/>.
        /// </summary>
        /// <param name="context">The database context to use.</param>
        public EfDeletableEntityRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        /// <inheritdoc/>
        public override IQueryable<TEntity> All() => base.All().Where(x => !x.IsDeleted);

        /// <inheritdoc/>
        public override IQueryable<TEntity> AllAsNoTracking() => base.AllAsNoTracking().Where(x => !x.IsDeleted);

        /// <inheritdoc/>
        public IQueryable<TEntity> AllWithDeleted() => base.All().IgnoreQueryFilters();

        /// <inheritdoc/>
        public IQueryable<TEntity> AllAsNoTrackingWithDeleted() => base.AllAsNoTracking().IgnoreQueryFilters();

        /// <inheritdoc/>
        public Task<TEntity> GetByIdWithDeletedAsync(params object[] id)
        {
            var getByIdPredicate = EfExpressionHelper.BuildByIdPredicate<TEntity>(this.Context, id);
            return this.AllWithDeleted().FirstOrDefaultAsync(getByIdPredicate);
        }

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
