using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Utilities;
using System.Linq.Expressions;

namespace BDK.Backend.Core.DataAccess
{
    public interface IGenericRepository<T> where T : BaseEntity, new()
    {
        IQueryable<T> GetAll();

        IQueryable<T> GetAllWithoutLogin();

        IQueryable<T> GetAllWithoutLoginWithPassive();

        IList<T> GetList(Expression<Func<T, bool>> filter = null);

        T Get(Expression<Func<T, bool>> filter);

        T GetById(Guid id);

        T GetByIdWithoutLogin(Guid id);

        IDataResult<T> Add(T entity, bool ForeignTable = false);

        IQueryable<T> GetAllWithIsDeletedTrueAndFalse();

        IQueryable<T> GetAllWithIsDeleted();

        T GetByIdWithPassive(Guid id);

        T GetByIdWithoutLoginWithPassive(Guid id);

        IDataResult<T> AddWithoutLogin(T entity);

        IQueryable<T> GetAllWithActive();

        IDataResult<T> Update(T entity);

        IDataResult<T> Delete(T entity);

        IDataResult<T> DeleteWithoutLogin(T entity);

        IDataResult<T> UpdateWithoutLogin(T entity);

        IQueryable<T> GetAllForOdataWithoutLoginWithPassive();

        T GetWithoutTenantId(Expression<Func<T, bool>> filter);

        IQueryable<T> GetAllForOdata();

        IQueryable<T> GetAllForOdataWithDeletedAndPassive();

        IQueryable<T> GetAllForOdataWithDeletedAndPassiveWithoutLogin();

        IQueryable<T> GetAllForOdataWithoutLogin();

        IQueryable<T> GetAllForOdataWithPassive();

        T GetWithPassive(Expression<Func<T, bool>> filter);

        IDataResult<List<T>> AddRange(List<T> entities);

        IDataResult<List<T>> AddRangeWithoutLogin(List<T> entities);

        IDataResult<List<T>> UpdateRange(List<T> entities);

        IDataResult<List<T>> UpdateRangeWithoutLogin(List<T> entities);

        IDataResult<List<T>> DeleteRange(List<T> entities);

        IDataResult<List<T>> DeleteRangeWithoutLogin(List<T> entities);

        IDataResult<T> HardDelete(T entity);

        public IQueryable<T> GetAllForWithoutLogin();

        bool Exist(Expression<Func<T, bool>> filter);
        IQueryable<T> GetAllWithIsDeletedTrueAndIsActiveFalse();

         }
}
