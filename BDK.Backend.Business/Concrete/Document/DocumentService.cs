using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Repositories;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Concrete
{
    public class DocumentService(IDocumentRepository _documentRepository,
                                 IMapper _mapper,
                                 IFileManagementService _fileManagementService) : IDocumentService
    {
        public IDataResult<Document> Add(DocumentAddDto document)
        {
            var fileResult = _fileManagementService.Add(document.file, Entities.Enums.BdkModuleEnum.Document);
            if (fileResult.Success)
            {
                var documentCreate = _mapper.Map<Document>(document);
                documentCreate.FileManagementId = fileResult.Data.Id;

                var documentResult = _documentRepository.Add(documentCreate);
                if (documentResult.Success)
                    return new SuccessDataResult<Document>(documentResult.Data);
                else
                    return new ErrorDataResult<Document>("Gider Oluşturulamadı");

            }
            return new ErrorDataResult<Document>("Dosya Okunamadı");
        }

        public IDataResult<Document> Delete(Guid id)
        {
            var model = _documentRepository.GetByIdWithPassive(id);
            _documentRepository.Delete(model);
            return new SuccessDataResult<Document>(model);
        }

        public IDataResult<IQueryable<DocumentVm>> GetListQueryableOdata()
        {
            IQueryable<Document> documens = _documentRepository.GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<DocumentVm>(documens);
            return new SuccessDataResult<IQueryable<DocumentVm>>(dtoList);
        }
    }
}
