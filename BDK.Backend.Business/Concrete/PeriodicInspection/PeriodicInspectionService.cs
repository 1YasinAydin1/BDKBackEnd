using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using BDK.Backend.Project.Communication.EmailManager;
using Microsoft.EntityFrameworkCore;

namespace BDK.Backend.Business.Concrete
{
    public class PeriodicInspectionService(IPeriodicInspectionRepository _periodicRepository,
                                           IMapper _mapper,
                                           IFileManagementService _fileManagementService,
                                           IEmailManager _emailManager,
                                           IUserRepository _userRepository) : IPeriodicInspectionService
    {
        public IDataResult<PeriodicInspection> Add(PeriodicInspectionAddDto periodicInspection)
        {
            var periodicInspectionCreate = _mapper.Map<PeriodicInspection>(periodicInspection);

            if (periodicInspection.file != null)
            {
                var fileResult = _fileManagementService.Add(periodicInspection.file, Entities.Enums.BdkModuleEnum.PeriodicInspection);
                if (!fileResult.Success)
                    return new ErrorDataResult<PeriodicInspection>("Dosya Okunamadı");
                periodicInspectionCreate.FileManagementId = fileResult.Data.Id;
            }

            var periodicInspectionResult = _periodicRepository.Add(periodicInspectionCreate);
            return periodicInspectionResult.Success
                ? new SuccessDataResult<PeriodicInspection>(periodicInspectionResult.Data)
                : new ErrorDataResult<PeriodicInspection>("Kayıt Oluşturulamadı");
        }

        public IDataResult<PeriodicInspection> Delete(Guid id)
        {
            var model = _periodicRepository.GetByIdWithPassive(id);
            _periodicRepository.Delete(model);
            return new SuccessDataResult<PeriodicInspection>(model);
        }

        public IDataResult<PeriodicInspectionVm> GetById(Guid id)
        {
            var result = _periodicRepository.GetById(id);
            var dto = _mapper.Map<PeriodicInspectionVm>(result);
            return new SuccessDataResult<PeriodicInspectionVm>(dto);
        }

        public IDataResult<IQueryable<PeriodicInspectionVm>> GetListQueryableOdata()
        {
            IQueryable<PeriodicInspection> periodicInspections = _periodicRepository.GetAllForOdataWithoutLoginWithPassive().Include(i => i.FileManagement);
            var dtoList = _mapper.ProjectTo<PeriodicInspectionVm>(periodicInspections);
            return new SuccessDataResult<IQueryable<PeriodicInspectionVm>>(dtoList);
        }

        public IDataResult<PeriodicInspection> Update(PeriodicInspectionUpdateDto periodicInspection)
        {
            var entity = _periodicRepository.GetById(periodicInspection.Id);
            _mapper.Map(periodicInspection, entity);
            _periodicRepository.Update(entity);
            return new SuccessDataResult<PeriodicInspection>(entity);
        }

        public IResult CriticalControl()
        {
            var startDate = DateTime.Now;
            var endDate = startDate.AddDays(10);
            var periodicInspections = _periodicRepository.GetAllForOdataWithoutLoginWithPassive()
                                                         .Include(i => i.Location)
                                                         .Include(i => i.SubFixture)
                                                         .Where(i => i.PeriodicFinishDate >= startDate && i.PeriodicFinishDate <= endDate)
                                                         .ToList();
            var users = _userRepository.GetAllWithoutLogin().Where(i => i.IsAdmin).Select(i=>i.Email).ToList();
            _emailManager.SendPeriodicInspectionNotificationEmail(periodicInspections, users);
            return new SuccessResult();
        }
    }
}
