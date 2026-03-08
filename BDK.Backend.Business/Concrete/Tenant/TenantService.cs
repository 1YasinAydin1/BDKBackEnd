using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Business.ValidationRules;
using BDK.Backend.Core.Aspects;
using BDK.Backend.Core.Utilities;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using FluentValidation;

namespace BDK.Backend.Business.Concrete
{
    public class TenantService(ITenantRepository _tenantRepository,
                               IMapper _mapper,
                               IUserService _userService) : ITenantService
    {

        [ValidationAspect(typeof(TenantAddValidation), Priority = 1)]
        [TransactionScopeAspect(Priority = 2)]
        public IResult AddWithUser(TenantAddDto dto)
        {
            var isTenantVknExist = _tenantRepository.Exist(x => x.Vkn == dto.Vkn);
            if (isTenantVknExist)
                throw new ValidationException(Messages.TenantVknAlreadyExists);

            var result = _tenantRepository.AddWithoutLogin(_mapper.Map<Tenant>(dto));
            if (!result.Success)
                return new ErrorResult();

            var resultUser = _userService.AddTenantFirstUser(_mapper.Map<User>(dto), result.Data);

            if (!resultUser.Success)
                return new ErrorResult("Bu mail zaten mevcut");
            return new SuccessResult(result.Data.Id.ToString());
        }

    }
}
