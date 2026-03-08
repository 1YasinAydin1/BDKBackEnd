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
    public class SteelConcreteService(ISteelConcreteRepository _steelConcreteRepository,
                                      IMapper _mapper,
                                      IFileManagementService _fileManagementService) : ISteelConcreteService
    {

        public IDataResult<SteelConcrete> Add(SteelConcreteAddDto steelConcreteAddDto)
        {
            var steelConcreteCreate = _mapper.Map<SteelConcrete>(steelConcreteAddDto);

            if (steelConcreteAddDto.file != null)
            {
                var fileResult = _fileManagementService.Add(steelConcreteAddDto.file, Entities.Enums.BdkModuleEnum.SteelConcrete);
                if (!fileResult.Success)
                    return new ErrorDataResult<SteelConcrete>("Dosya Okunamadı");
                steelConcreteCreate.FileManagementId = fileResult.Data.Id;
            }

            var steelConcreteResult = _steelConcreteRepository.Add(steelConcreteCreate);
            return steelConcreteResult.Success
                ? new SuccessDataResult<SteelConcrete>(steelConcreteResult.Data)
                : new ErrorDataResult<SteelConcrete>("Kayıt Oluşturulamadı");
        }

        public IDataResult<SteelConcrete> Update(SteelConcreteUpdateDto steelConcreteUpdateDto)
        {
            var entity = _steelConcreteRepository.GetById(steelConcreteUpdateDto.Id);
            _mapper.Map(steelConcreteUpdateDto, entity);
            _steelConcreteRepository.Update(entity);
            return new SuccessDataResult<SteelConcrete>(entity);
        }

        public IDataResult<SteelConcrete> Delete(Guid id)
        {
            var model = _steelConcreteRepository.GetByIdWithPassive(id);
            _steelConcreteRepository.Delete(model);
            return new SuccessDataResult<SteelConcrete>(model);
        }

        public IDataResult<SteelConcreteVm> GetById(Guid id)
        {
            var result = _steelConcreteRepository.GetById(id);
            var dto = _mapper.Map<SteelConcreteVm>(result);
            return new SuccessDataResult<SteelConcreteVm>(dto);
        }

        public IDataResult<IQueryable<SteelConcreteVm>> GetListQueryableOdata()
        {
            IQueryable<SteelConcrete> steelConcretes = _steelConcreteRepository.GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<SteelConcreteVm>(steelConcretes);
            return new SuccessDataResult<IQueryable<SteelConcreteVm>>(dtoList);
        }
    }
}
