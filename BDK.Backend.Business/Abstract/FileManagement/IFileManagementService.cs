using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Enums;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Business.Abstract
{
    public interface IFileManagementService
    {
        IDataResult<FileManagement> Add(IFormFile file, BdkModuleEnum fileContentEnum, Guid? empDefId = default);
        IDataResult<FileManagementFileVm> GetFile(Guid id);
        IDataResult<IQueryable<FileManagementVm>> GetListQueryableOdata();
    }
}
