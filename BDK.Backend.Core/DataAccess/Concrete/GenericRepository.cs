using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BDK.Backend.Core.DataAccess.Concrete
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
        where TEntity : BaseEntity, new()
    {
        protected readonly DbContext Context;
        protected readonly DbSet<TEntity> DbSet;
        private readonly IHttpAccessorHelper _httpAccessorHelper;

        public GenericRepository(DbContext context, IHttpAccessorHelper httpAccessorHelper)
        {
            Context = context;
            _httpAccessorHelper = httpAccessorHelper;
            DbSet = Context.Set<TEntity>();
            IsTenant = typeof(ITenant).IsAssignableFrom(typeof(TEntity));
        }

        private bool IsTenant { get; }

        public IQueryable<TEntity> GetAll()
        {
            if (IsTenant)
            {
                return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId());
            }

            return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive);
        }

        public IQueryable<TEntity> GetAllWithoutLogin()
        {
            return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive);
        }

        public IQueryable<TEntity> GetAllWithoutLoginWithPassive()
        {
            return DbSet.AsQueryable().Where(x => !x.IsDeleted);
        }

        public IQueryable<TEntity> GetAllWithIsDeleted()
        {
            return DbSet.AsQueryable().Where(x => x.IsDeleted && x.IsActive);
        }

        public IQueryable<TEntity> GetAllWithIsDeletedTrueAndFalse()
        {
            return DbSet.AsQueryable().Where(x => x.IsActive);
        }

        public IQueryable<TEntity> GetAllWithIsDeletedTrueAndIsActiveFalse()
        {
            return DbSet.AsQueryable().Where(x => x.IsDeleted && !x.IsActive);
        }

        public virtual IQueryable<TEntity> GetAllForOdata()
        {
            if (IsTenant)
            {
                return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).AsNoTracking();
            }

            return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive).AsNoTracking();
        }

        public virtual IQueryable<TEntity> GetAllForOdataWithDeletedAndPassive()
        {
            if (IsTenant)
            {
                return DbSet.AsQueryable().Where(x => ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).AsNoTracking();
            }

            return DbSet.AsQueryable().AsNoTracking();
        }

        public virtual IQueryable<TEntity> GetAllForOdataWithDeletedAndPassiveWithoutLogin()
        {
            return DbSet.AsQueryable().AsNoTracking();
        }

        public virtual IQueryable<TEntity> GetAllForOdataWithPassive()
        {
            if (IsTenant)
            {
                return DbSet.AsQueryable().Where(x => !x.IsDeleted && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).AsNoTracking();
            }

            return DbSet.AsQueryable().Where(x => !x.IsDeleted).AsNoTracking();
        }

        public IQueryable<TEntity> GetAllForOdataWithoutLogin()
        {
            return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive).AsNoTracking();
        }

        public IQueryable<TEntity> GetAllForWithoutLogin()
        {
            return DbSet.AsQueryable().Where(x => !x.IsDeleted && x.IsActive);
        }

        public IQueryable<TEntity> GetAllForOdataWithoutLoginWithPassive()
        {
            return DbSet.AsQueryable().Where(x => !x.IsDeleted).AsNoTracking();
        }

        public IQueryable<TEntity> GetAllWithActive()
        {
            if (IsTenant)
            {
                return DbSet.AsQueryable().Where(x => !x.IsDeleted && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId());
            }

            return DbSet.AsQueryable().Where(x => !x.IsDeleted);
        }

        public IList<TEntity> GetList(Expression<Func<TEntity, bool>> filter = null)
        {
            return filter == null
                ? DbSet.ToList()
                : DbSet.Where(filter).ToList();
        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
            if (IsTenant)
            {
                return DbSet.Where(x => !x.IsDeleted && x.IsActive && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).FirstOrDefault(filter);
            }

            return DbSet.Where(x => !x.IsDeleted && x.IsActive).FirstOrDefault(filter);
        }

        public TEntity GetWithPassive(Expression<Func<TEntity, bool>> filter)
        {
            if (IsTenant)
            {
                return DbSet.Where(x => !x.IsDeleted && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).FirstOrDefault(filter);
            }

            return DbSet.Where(x => !x.IsDeleted).FirstOrDefault(filter);
        }

        public TEntity GetWithoutTenantId(Expression<Func<TEntity, bool>> filter)
        {
            return DbSet.Where(x => !x.IsDeleted && x.IsActive).FirstOrDefault(filter);
        }

        public TEntity GetByIdWithPassive(Guid id)
        {
            if (IsTenant)
            {
                return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId());
            }

            return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public TEntity GetByIdWithoutLoginWithPassive(Guid id)
        {
            return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public TEntity GetById(Guid id)
        {
            if (IsTenant)
            {
                return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted && x.IsActive && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId());
            }

            return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted && x.IsActive);
        }

        public TEntity GetByIdWithoutLogin(Guid id)
        {
            return DbSet.FirstOrDefault(x => x.Id == id && !x.IsDeleted && x.IsActive);
        }

        public IDataResult<TEntity> Add(TEntity entity,bool ForeignTable = false)
        {
            entity.AddDate = DateTime.Now;
            entity.AddUserId = _httpAccessorHelper.GetUserId();

            if (IsTenant)
            {
                typeof(ITenant).GetProperty(nameof(ITenant.TenantId)).SetValue(entity, _httpAccessorHelper.GetTenantId());
            }

            if (ForeignTable)
            {
                Context.Set<TEntity>().Add(entity);
                Context.SaveChanges();
                return new SuccessDataResult<TEntity>(entity);
            }
            else
            {
                var addedEntity = Context.Entry(entity);
                addedEntity.State = EntityState.Added;
                Context.SaveChanges();
                return new SuccessDataResult<TEntity>(addedEntity.Entity);
            }
        }

        public IDataResult<TEntity> AddWithoutLogin(TEntity entity)
        {
            entity.AddDate = DateTime.Now;
            entity.AddUserId = Guid.Empty;

            var addedEntity = Context.Entry(entity);
            addedEntity.State = EntityState.Added;
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(addedEntity.Entity);
        }

        public IDataResult<TEntity> Update(TEntity entity)
        {
            entity.UpdateDate = DateTime.Now;
            entity.UpdateUserId = _httpAccessorHelper.GetUserId();

            var updatedEntity = Context.Entry(entity);
            updatedEntity.State = EntityState.Modified;
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(updatedEntity.Entity);
        }

        public IDataResult<TEntity> UpdateWithoutLogin(TEntity entity)
        {
            entity.UpdateDate = DateTime.Now;

            var updatedEntity = Context.Entry(entity);
            updatedEntity.State = EntityState.Modified;
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(updatedEntity.Entity);
        }

        public IDataResult<TEntity> Delete(TEntity entity)
        {
            entity.DeleteDate = DateTime.Now;
            entity.DeleteUserId = _httpAccessorHelper.GetUserId();
            entity.IsDeleted = true;
            entity.IsActive = false;

            var deletedEntity = Context.Entry(entity);
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(deletedEntity.Entity);
        }

        public IDataResult<TEntity> DeleteWithoutLogin(TEntity entity)
        {
            entity.DeleteDate = DateTime.Now;
            entity.DeleteUserId = Guid.Empty;
            entity.IsDeleted = true;
            entity.IsActive = false;

            var deletedEntity = Context.Entry(entity);
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(deletedEntity.Entity);
        }

        public IDataResult<TEntity> HardDelete(TEntity entity)
        {
            Context.Remove(entity);
            Context.SaveChanges();
            return new SuccessDataResult<TEntity>(entity);
        }

        public IDataResult<List<TEntity>> AddRange(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.AddDate = DateTime.Now;
                x.AddUserId = _httpAccessorHelper.GetUserId();

                if (IsTenant)
                {
                    typeof(ITenant).GetProperty(nameof(ITenant.TenantId)).SetValue(x, _httpAccessorHelper.GetTenantId());
                }
            });

            DbSet.AddRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public IDataResult<List<TEntity>> AddRangeWithoutLogin(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.AddDate = DateTime.Now;
                x.AddUserId = Guid.Empty;
            });

            DbSet.AddRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public IDataResult<List<TEntity>> UpdateRange(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.UpdateDate = DateTime.Now;
                x.UpdateUserId = _httpAccessorHelper.GetUserId();
            });

            DbSet.UpdateRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public IDataResult<List<TEntity>> UpdateRangeWithoutLogin(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.UpdateDate = DateTime.Now;
                x.UpdateUserId = Guid.Empty;
            });

            DbSet.UpdateRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public IDataResult<List<TEntity>> DeleteRange(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.DeleteDate = DateTime.Now;
                x.DeleteUserId = _httpAccessorHelper.GetUserId();
                x.IsDeleted = true;
                x.IsActive = false;
            });

            DbSet.UpdateRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public IDataResult<List<TEntity>> DeleteRangeWithoutLogin(List<TEntity> entities)
        {
            entities.ForEach(x =>
            {
                x.DeleteDate = DateTime.Now;
                x.DeleteUserId = Guid.Empty;
                x.IsDeleted = true;
                x.IsActive = false;
            });

            DbSet.UpdateRange(entities);
            Context.SaveChanges();
            return new SuccessDataResult<List<TEntity>>(entities);
        }

        public bool Exist(Expression<Func<TEntity, bool>> filter)
        {
            if (IsTenant)
            {
                return DbSet.Where(x => !x.IsDeleted && x.IsActive && ((ITenant)x).TenantId == _httpAccessorHelper.GetTenantId()).Any(filter);
            }

            return DbSet.Where(x => !x.IsDeleted && x.IsActive).Any(filter);
        }
    }
}
