using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.DataAccess.Concrete.Repositories;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
using BDK.Backend.Project.Communication.EmailManager;
using System.ComponentModel.DataAnnotations;

namespace BDK.Backend.Business.Concrete
{
    public class UserService(IUserRepository _userRepository,
                             IHttpAccessorHelper _httpAccessorHelper,
                             IEmailManager _emailManager,
                             IMapper _mapper) : IUserService
    {
        public User GetByMail(string email)
        {
            return _userRepository.GetWithoutTenantId(u => u.Email == email);
        }

        public IDataResult<User> Add(UserAddDto dto)
        {
            var user = _mapper.Map<User>(dto);
            user.PsrGuid = Guid.NewGuid();
            _userRepository.Add(user);
            _emailManager.SendCreatePasswordEmail(user.PsrGuid.Value, user.Email);
            return new SuccessDataResult<User>(user, Messages.UserRegistered);
        }

        public IResult AddTenantFirstUser(User user, Tenant tenant)
        {
            var userInDb = _userRepository.Get(x => x.Email == user.Email);
            if (userInDb != null)
                return new ErrorResult();
            user.PsrGuid = Guid.NewGuid();
            user.TenantId = tenant.Id;
            _userRepository.AddWithoutLogin(user);

            _emailManager.SendCreatePasswordEmail(user.PsrGuid.Value, user.Email);

            return new SuccessResult();
        }

        public IDataResult<IQueryable<UserVm>> GetListQueryableOdata()
        {
            IQueryable<User> users = _userRepository
                 .GetAllForOdataWithoutLoginWithPassive();
            var dtoList = _mapper.ProjectTo<UserVm>(users);
            return new SuccessDataResult<IQueryable<UserVm>>(dtoList);
        }

        public IDataResult<bool> UserAdminControl()
        {
            var userId = _httpAccessorHelper.GetUserId();
            var userToCheck = _userRepository.GetById(userId);
            return new SuccessDataResult<bool>(userToCheck.IsAdmin);
        }

        public IDataResult<User> ActiveStatusChange(Guid id)
        {
            var model = _userRepository.GetByIdWithPassive(id);
            model.IsActive = !model.IsActive;
            _userRepository.Update(model);
            return new SuccessDataResult<User>(model);
        }

        public IDataResult<User> Delete(Guid id)
        {
            var model = _userRepository.GetByIdWithPassive(id);
            _userRepository.Delete(model);
            return new SuccessDataResult<User>(model);
        }

        public IDataResult<UserVm> GetById(Guid id)
        {
            var result = _userRepository.GetById(id);
            var dto = _mapper.Map<UserVm>(result);
            return new SuccessDataResult<UserVm>(dto);
        }

        public IDataResult<User> Update(UserUpdateDto user)
        {
            var entity = _userRepository.GetById(user.Id);
            _mapper.Map(user, entity);
            _userRepository.Update(entity);
            return new SuccessDataResult<User>(entity);
        }

        public IDataResult<User> UpdateAuthority(UserUpdateAuthorityDto user)
        {
            var entity = _userRepository.GetById(user.Id);
            _mapper.Map(user, entity);
            _userRepository.Update(entity);
            return new SuccessDataResult<User>(entity);
        }
    }
}
