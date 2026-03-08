using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IPeriodicInspectionService
    {
        IDataResult<PeriodicInspection> Add(PeriodicInspectionAddDto periodicInspection);
        IDataResult<IQueryable<PeriodicInspectionVm>> GetListQueryableOdata();
        IDataResult<PeriodicInspectionVm> GetById(Guid id);
        IDataResult<PeriodicInspection> Update(PeriodicInspectionUpdateDto periodicInspection);
        IDataResult<PeriodicInspection> Delete(Guid id);
        IResult CriticalControl();
    }
}
