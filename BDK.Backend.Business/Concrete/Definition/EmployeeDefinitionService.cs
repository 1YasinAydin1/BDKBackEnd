using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Mvc;

namespace BDK.Backend.Business.Concrete
{
    public class EmployeeDefinitionService(IEmployeeDefinitionRepository _employeeDefinitionRepository,
                                           IMapper _mapper,
                                           IFileManagementService _fileManagementService) : IEmployeeDefinitionService
    {
        public IDataResult<EmployeeDefinition> Add(EmployeeDefinitionAddDto definition)
        {
            var dto = _mapper.Map<EmployeeDefinition>(definition);
            var result = _employeeDefinitionRepository.Add(dto);
            if (result.Success)
            {
                foreach (var item in definition.Files)
                    _fileManagementService.Add(item,
                         Entities.Enums.BdkModuleEnum.EmployeeDefinition,
                         result.Data.Id);
            }
            return new SuccessDataResult<EmployeeDefinition>(result.Data);
        }

        public IDataResult<EmployeeDefinition> Delete(Guid id)
        {
            var model = _employeeDefinitionRepository.GetByIdWithPassive(id);
            _employeeDefinitionRepository.Delete(model);
            return new SuccessDataResult<EmployeeDefinition>(model);
        }

        public IDataResult<EmployeeDefinitionVm> GetById(Guid id)
        {
            var result = _employeeDefinitionRepository.GetById(id);
            var dto = _mapper.Map<EmployeeDefinitionVm>(result);
            return new SuccessDataResult<EmployeeDefinitionVm>(dto);
        }

        public IDataResult<IQueryable<EmployeeDefinitionVm>> GetListQueryableOdata()
        {
            IQueryable<EmployeeDefinition> employeeDefinitions = _employeeDefinitionRepository
                .GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<EmployeeDefinitionVm>(employeeDefinitions);
            return new SuccessDataResult<IQueryable<EmployeeDefinitionVm>>(dtoList);
        }

        public IDataResult<EmployeeDefinition> Update(EmployeeDefinitionUpdateDto definition)
        {
            var entity = _employeeDefinitionRepository.GetById(definition.Id);
            _mapper.Map(definition, entity);
            _employeeDefinitionRepository.Update(entity);
            return new SuccessDataResult<EmployeeDefinition>(entity);
        }

        public IDataResult<EmployeeDefinition> UpdateExit(EmployeeDefinitionExitUpdateDto definition)
        {
            var entity = _employeeDefinitionRepository.GetById(definition.Id);
            entity.InsuranceExitDate = definition.InsuranceExitDate;
            var result = _employeeDefinitionRepository.Update(entity);

            if (result.Success)
            {
                foreach (var item in definition.Files)
                    _fileManagementService.Add(item,
                         Entities.Enums.BdkModuleEnum.EmployeeDefinition,
                         definition.Id);
            }
            return new SuccessDataResult<EmployeeDefinition>(entity);
        }
    }
}
