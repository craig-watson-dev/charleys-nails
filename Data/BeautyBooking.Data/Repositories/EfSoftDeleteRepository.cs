// BeautyBooking.Data.Repositories\EfSoftDeleteRepository.cs //
namespace BeautyBooking.Data.Repositories
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Models.Common;
    using BeautyBooking.Data.Repositories.Common;
    using Microsoft.EntityFrameworkCore;

    public class EfSoftDeleteRepository<TEntity> : EfAppRepository<TEntity>, ISoftDeleteRepository<TEntity>
        where TEntity : class, IDeletableEntity
    {
        public EfSoftDeleteRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override IQueryable<TEntity> All() =>
            base.All().Where(x => !x.IsDeleted);

        public override IQueryable<TEntity> AllAsNoTracking() =>
            base.AllAsNoTracking().Where(x => !x.IsDeleted);

        public IQueryable<TEntity> AllWithDeleted() =>
            base.All().IgnoreQueryFilters();

        public IQueryable<TEntity> AllAsNoTrackingWithDeleted() =>
            base.AllAsNoTracking().IgnoreQueryFilters();

        public Task<TEntity> GetByIdWithDeletedAsync(params object[] id)
        {
            var predicate = EfExpressionHelper.BuildByIdPredicate<TEntity>(this.Context, id);
            return this.AllWithDeleted().FirstOrDefaultAsync(predicate);
        }

        public override void Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            entity.DeletedOn = DateTime.UtcNow;

            this.Update(entity);
        }

        public void HardDelete(TEntity entity) =>
            base.Delete(entity);

        public void Restore(TEntity entity)
        {
            entity.IsDeleted = false;
            entity.DeletedOn = null;

            this.Update(entity);
        }
    }
}
