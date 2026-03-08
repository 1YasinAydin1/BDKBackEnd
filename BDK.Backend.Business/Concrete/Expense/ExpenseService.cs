using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.EntityFrameworkCore;

namespace BDK.Backend.Business.Concrete
{
    public class ExpenseService(IExpenseRepository _expenseRepository,
                                IMapper _mapper,
                                IFileManagementService _fileManagementService) : IExpenseService
    {

        public IDataResult<IQueryable<ExpenseVm>> GetListQueryableOdata()
        {
            IQueryable<Expense> progressPayments = _expenseRepository.GetAllForOdataWithoutLoginWithPassive().Include(i => i.FileManagement);
            var dtoList = _mapper.ProjectTo<ExpenseVm>(progressPayments);
            return new SuccessDataResult<IQueryable<ExpenseVm>>(dtoList);
        }
        public IDataResult<Expense> ActiveStatusChange(Guid id)
        {
            var model = _expenseRepository.GetByIdWithPassive(id);
            model.IsActive = !model.IsActive;
            _expenseRepository.Update(model);
            return new SuccessDataResult<Expense>(model);
        }

        public IDataResult<Expense> Delete(Guid id)
        {
            var model = _expenseRepository.GetByIdWithPassive(id);
            _expenseRepository.Delete(model);
            return new SuccessDataResult<Expense>(model);
        }

        public IDataResult<Expense> Add(ExpenseAddDto expense)
        {
            var expenseCreate = _mapper.Map<Expense>(expense);

            if (expense.file != null)
            {
                var fileResult = _fileManagementService.Add(expense.file, Entities.Enums.BdkModuleEnum.Expenses);
                if (!fileResult.Success)
                    return new ErrorDataResult<Expense>("Dosya Okunamadı");

                expenseCreate.FileManagementId = fileResult.Data.Id;
            }

            var expenseResult = _expenseRepository.Add(expenseCreate);
            return expenseResult.Success
                ? new SuccessDataResult<Expense>(expenseResult.Data)
                : new ErrorDataResult<Expense>("Gider Oluşturulamadı");
        }

        public IDataResult<ExpenseVm> GetById(Guid id)
        {
            var result = _expenseRepository.GetById(id);
            var dto = _mapper.Map<ExpenseVm>(result);
            return new SuccessDataResult<ExpenseVm>(dto);
        }

        public IDataResult<Expense> Update(ExpenseUpdateDto expense)
        {
            var entity = _expenseRepository.GetById(expense.Id);
            _mapper.Map(expense, entity);
            _expenseRepository.Update(entity);
            return new SuccessDataResult<Expense>(entity);
        }
    }
}
