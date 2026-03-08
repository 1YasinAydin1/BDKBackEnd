using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Concrete
{
    public class TimeSheetService(ITimeSheetRepository _timeSheetRepository,
                                  IMapper _mapper,
                                  IEmployeeDefinitionRepository _employeeDefinitionRepository) : ITimeSheetService
    {
        public IDataResult<bool> Add(TimeSheetAddDto addDto)
        {
            if (addDto.Contents.Count > 0)
            {
                var item = addDto.Contents[0];
                var result = _timeSheetRepository.GetAllForOdataWithoutLoginWithPassive()
                                                 .FirstOrDefault(i => i.EmployeeDefinitionId == item.EmployeeDefinitionId
                                                 && i.DayDate == item.DayDate);
                if (result != null)
                    return new ErrorDataResult<bool>(false, "İlgili tarih için kayıt zaten var");
                var dtoList = _mapper.Map<List<TimeSheet>>(addDto.Contents);
                _timeSheetRepository.AddRange(dtoList);
                return new SuccessDataResult<bool>(true);
            }
            return new SuccessDataResult<bool>(false);
        }

        public IDataResult<IQueryable<TimeSheetVm>> GetListQueryableOdata(Guid locationId)
        {
            var timeSheets = _timeSheetRepository
                                 .GetAllForOdataWithoutLoginWithPassive()
                                 .Where(i => _employeeDefinitionRepository
                                     .GetAll()
                                     .Where(e => e.LocationId == locationId && e.InsuranceExitDate == default)
                                     .Select(e => e.Id)
                                     .Contains(i.EmployeeDefinitionId)
                                 );
            var s = timeSheets.Where(i => i.EmployeeDefinitionId == Guid.Parse("97490DBA-3EA7-4FFE-B585-14A53CD2430B"));
            var dtoList = _mapper.ProjectTo<TimeSheetVm>(timeSheets);
            return new SuccessDataResult<IQueryable<TimeSheetVm>>(dtoList);
        }
    }
}
