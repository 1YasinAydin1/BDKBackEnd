using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface ISteelConcreteService
    {
        IDataResult<SteelConcrete> Add(SteelConcreteAddDto expense);
        IDataResult<IQueryable<SteelConcreteVm>> GetListQueryableOdata();
        IDataResult<SteelConcreteVm> GetById(Guid id);
        IDataResult<SteelConcrete> Delete(Guid id);
        IDataResult<SteelConcrete> Update(SteelConcreteUpdateDto steelConcreteUpdateDto);
    }
}
