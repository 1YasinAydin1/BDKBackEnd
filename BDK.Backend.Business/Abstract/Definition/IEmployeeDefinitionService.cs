using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IEmployeeDefinitionService
    {
        IDataResult<EmployeeDefinition> Add(EmployeeDefinitionAddDto definition);
        IDataResult<EmployeeDefinition> Delete(Guid id);
        IDataResult<EmployeeDefinitionVm> GetById(Guid id);
        IDataResult<IQueryable<EmployeeDefinitionVm>> GetListQueryableOdata();
        IDataResult<EmployeeDefinition> Update(EmployeeDefinitionUpdateDto expense);
        IDataResult<EmployeeDefinition> UpdateExit(EmployeeDefinitionExitUpdateDto definition);
    }
}
