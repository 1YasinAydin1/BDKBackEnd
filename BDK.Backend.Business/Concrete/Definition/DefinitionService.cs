using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Concrete
{
    public class DefinitionService(IDefinitionRepository _definitionRepository,
                                   IMapper _mapper,
                                   IExpenseRepository _expenseRepository) : IDefinitionService
    {
        public IDataResult<Definition> Add(DefinitionAddDto definition)
        {
            var dto = _mapper.Map<Definition>(definition);
            var result = _definitionRepository.Add(dto);
            return new SuccessDataResult<Definition>(result.Data);
        }

        public IDataResult<Definition> ActiveStatusChange(Guid id)
        {
            if (_expenseRepository.GetAll().Any(i => i.DefinitionId == id))
                return new ErrorDataResult<Definition>(Messages.CannotBePassive);
            var model = _definitionRepository.GetByIdWithPassive(id);
            model.IsActive = !model.IsActive;
            _definitionRepository.Update(model);
            return new SuccessDataResult<Definition>(model);
        }

        public IDataResult<Definition> Delete(Guid id)
        {
            if (_expenseRepository.GetAll().Any(i => i.DefinitionId == id))
                return new ErrorDataResult<Definition>(Messages.RecordBeingUsed);
            var model = _definitionRepository.GetByIdWithPassive(id);
            _definitionRepository.Delete(model);
            return new SuccessDataResult<Definition>(model);
        }

        public IDataResult<IQueryable<DefinitionVm>> GetListQueryableOdata()
        {
            IQueryable<Definition> definitions = _definitionRepository
                .GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<DefinitionVm>(definitions);
            return new SuccessDataResult<IQueryable<DefinitionVm>>(dtoList);
        }

        public IDataResult<DefinitionVm> GetById(Guid id)
        {
            var result = _definitionRepository.GetById(id);
            var dto = _mapper.Map<DefinitionVm>(result);
            return new SuccessDataResult<DefinitionVm>(dto);
        }

        public IDataResult<Definition> Update(DefinitionUpdateDto expense)
        {
            var entity = _definitionRepository.GetById(expense.Id);
            _mapper.Map(expense, entity);
            _definitionRepository.Update(entity);
            return new SuccessDataResult<Definition>(entity);
        }
    }
}
