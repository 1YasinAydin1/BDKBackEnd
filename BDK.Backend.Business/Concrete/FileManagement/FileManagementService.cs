using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Repositories;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Enums;
using BDK.Backend.Entities.Vms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BDK.Backend.Business.Concrete
{
    public class FileManagementService(IHostingEnvironment _hostingEnvironment,
                                       IFileManagementRepository _fileManagementRepository,
                                       IMapper _mapper) : IFileManagementService
    {
        public IDataResult<FileManagement> Add(IFormFile file, BdkModuleEnum fileContentEnum, Guid? empDefId = default)
        {
            var filePath = $@"{_hostingEnvironment.ContentRootPath}\Files\Pdfs\{file.FileName}";

            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var fileManagementCreate = new FileManagement()
            {
                FileContent = fileContentEnum,
                Name = file.FileName,
                EmployeeDefinitionId = empDefId
            };
            var fileManagementResult = _fileManagementRepository.Add(fileManagementCreate);

            return new SuccessDataResult<FileManagement>(fileManagementResult.Data);
        }

        public IDataResult<FileManagementFileVm> GetFile(Guid id)
        {
            var fileManagement = _fileManagementRepository.GetById(id);
            if (fileManagement == null)
                return new ErrorDataResult<FileManagementFileVm>("Dosya Bulunamadı");

            var filePath = $@"{_hostingEnvironment.ContentRootPath}\Files\Pdfs\{fileManagement.Name}";
            return new SuccessDataResult<FileManagementFileVm>(new FileManagementFileVm()
            {
                path = filePath,
                type = fileManagement.FileContent
            });
        }

        public IDataResult<IQueryable<FileManagementVm>> GetListQueryableOdata()
        {
            IQueryable<FileManagement> fileManagements = _fileManagementRepository
                .GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<FileManagementVm>(fileManagements);
            return new SuccessDataResult<IQueryable<FileManagementVm>>(dtoList);
        }
    }
}
