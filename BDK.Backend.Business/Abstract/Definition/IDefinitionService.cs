using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IDefinitionService
    {
        IDataResult<Definition> ActiveStatusChange(Guid id);
        IDataResult<Definition> Add(DefinitionAddDto definition);
        IDataResult<Definition> Delete(Guid id);
        IDataResult<DefinitionVm> GetById(Guid id);
        IDataResult<IQueryable<DefinitionVm>> GetListQueryableOdata();
        IDataResult<Definition> Update(DefinitionUpdateDto expense);
    }
}
