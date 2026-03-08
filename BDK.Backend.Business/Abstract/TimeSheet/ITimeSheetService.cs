using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface ITimeSheetService
    {
        IDataResult<bool> Add(TimeSheetAddDto addDto);
        IDataResult<IQueryable<TimeSheetVm>> GetListQueryableOdata(Guid locationId);
    }
}
