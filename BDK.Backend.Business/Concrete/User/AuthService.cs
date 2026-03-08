using AutoMapper;
using BDK.Backend.Business.Abstract;
using BDK.Backend.Core.Entities.Dtos;
using BDK.Backend.Core.Helpers;
using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Results;
using BDK.Backend.Core.Utilities.Security;
using BDK.Backend.Core.Utilities.Security.Jwt;
using BDK.Backend.DataAccess.Abstract.Repository;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BDK.Backend.Business.Concrete
{
    public class AuthService(IUserService _userService,
                             IJwtHelper _tokenHelper,
                             IMapper _mapper,
                             IUserRepository _userRepository,
                             ITenantRepository _tenantRepository,
                             IHttpAccessorHelper _httpAccessorHelper) : IAuthService
    {
        public IDataResult<User> Login(UserLoginDto userLoginDto)
        {
            var userToCheck = _userService.GetByMail(userLoginDto.Email);
            if (userToCheck == null)
                throw new ValidationException(Messages.UserNotFound);
            if (userToCheck.PsrHash == null || userToCheck.PsrSalt == null)
                throw new ValidationException(Messages.CreatePassword);
            if (!HashingHelper.VerifyPasswordHash(userLoginDto.Password, userToCheck.PsrHash, userToCheck.PsrSalt))
                throw new ValidationException(Messages.PasswordError);

            userToCheck.LastLoginDate = DateTime.Now;
            _userRepository.UpdateWithoutLogin(userToCheck);
            userToCheck.Tenant = _tenantRepository.GetById(userToCheck.TenantId);

            return new SuccessDataResult<User>(userToCheck, Messages.SuccessfulLogin);
        }

        public IDataResult<AccessToken> CreateAccessToken(User user)
        {
            var userDto = _mapper.Map<CoreUserDto>(user);
            var accessToken = _tokenHelper.CreateToken(userDto);
            return new SuccessDataResult<AccessToken>(accessToken, Messages.AccessTokenCreated);
        }

        public IDataResult<User> NewPasswordCreate(CreatePasswordDto resetPassword)
        {
            foreach (var property in typeof(CreatePasswordDto).GetProperties())
            {
                var value = property.GetValue(resetPassword);
                if (value != null && string.IsNullOrWhiteSpace(value.ToString()))
                    throw new ValidationException(Messages.EmptyError);
            }
            var user = _userRepository.GetWithoutTenantId(x => x.PsrGuid == resetPassword.PsrGuid);
            if (user == null)
            {
                throw new ValidationException(Messages.UserNotFound);
            }
            var passwordValid = Regex.Match(resetPassword.Password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,})");
            if (!passwordValid.Success)
            {
                throw new ValidationException(Messages.PasswordFormatError);
            }
            HashingHelper.CreatePasswordHash(resetPassword.Password, out byte[] passwordHash, out byte[] passwordSalt);
            user.PsrHash = passwordHash;
            user.PsrSalt = passwordSalt;
            user.PsrGuid = null;
            _userRepository.UpdateWithoutLogin(user);
            return new SuccessDataResult<User>(user);
        }

        public IDataResult<User> UserEmailControl(UserLoginDto control)
        {
            var userToCheck = _userService.GetByMail(control.Email);
            if (userToCheck == null)
                throw new ValidationException(Messages.UserNotFound);
            return new SuccessDataResult<User>(userToCheck);
        }

        public IResult ForgotPassword(UserLoginDto forgotPassword)
        {
            var user = _userService.GetByMail(forgotPassword.Email);
            if (user == null)
                throw new ValidationException(Messages.UserNotFound);

            var passwordValid = Regex.Match(forgotPassword.Password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,})");
            if (!passwordValid.Success)
                throw new ValidationException(Messages.PasswordFormatError);

            HashingHelper.CreatePasswordHash(forgotPassword.Password, out byte[] passwordHash, out byte[] passwordSalt);
            user.PsrHash = passwordHash;
            user.PsrSalt = passwordSalt;
            user.UpdateUserId = user.Id;
            user.PsrGuid = null;
            _userRepository.UpdateWithoutLogin(user);
            //AddPasswordHistory(user);
            return new SuccessDataResult<User>(user);
        }

        public IDataResult<AccessToken> RefreshToken()
        {
            var userId = _httpAccessorHelper.GetUserId();

            var userDetail = _userRepository.GetByIdWithoutLogin(userId);
            if (userDetail == null)
                return new ErrorDataResult<AccessToken>(Messages.UserNotFound);

            var userDto = _mapper.Map<CoreUserDto>(userDetail);
            var accessToken = _tokenHelper.CreateToken(userDto);
            return new SuccessDataResult<AccessToken>(accessToken, Messages.AccessTokenCreated);
        }
    }
}
