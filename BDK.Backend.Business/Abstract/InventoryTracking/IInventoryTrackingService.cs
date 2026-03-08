using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IInventoryTrackingService
    {
        IDataResult<InventoryTracking> Add(InventoryTrackingAddDto expense);
        IDataResult<IQueryable<InventoryTrackingVm>> GetListQueryableOdata();
        IDataResult<InventoryTrackingVm> GetById(Guid id);
        IDataResult<InventoryTracking> Delete(Guid id);
        IDataResult<InventoryTracking> ActiveStatusChange(Guid id);
        IDataResult<InventoryTracking> Update(InventoryTrackingUpdateDto updateDto);
    }
}
