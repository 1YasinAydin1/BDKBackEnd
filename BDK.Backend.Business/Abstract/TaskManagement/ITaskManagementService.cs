using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface ITaskManagementService
    {
        IDataResult<TaskManagement> Add(TaskManagementAddDto addDto);
        IDataResult<IQueryable<TaskManagementVm>> GetListQueryableOdata();
        IDataResult<TaskManagementVm> GetById(Guid id);
        IDataResult<TaskManagement> Delete(Guid id);
        IDataResult<TaskManagement> Update(TaskManagementUpdateDto updateDto);
    }
}
