using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IExpenseService
    {
        IDataResult<Expense> Add(ExpenseAddDto expense);
        IDataResult<Expense> ActiveStatusChange(Guid id);
        IDataResult<IQueryable<ExpenseVm>> GetListQueryableOdata();
        IDataResult<ExpenseVm> GetById(Guid id);
        IDataResult<Expense> Update(ExpenseUpdateDto expense);
        IDataResult<Expense> Delete(Guid id);
    }
}
