using BDK.Backend.Core.Utilities;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Abstract
{
    public interface IDocumentService
    {
        IDataResult<Document> Add(DocumentAddDto document);
        IDataResult<IQueryable<DocumentVm>> GetListQueryableOdata();
        IDataResult<Document> Delete(Guid id);
    }
}
