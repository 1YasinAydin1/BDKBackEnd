using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IInventoryReportService
    {
        IDataResult<IQueryable<InventoryReportVm>> GetListQueryableOdata();
        IDataResult<bool> Add(InventoryReportAddDto report);
    }
}
