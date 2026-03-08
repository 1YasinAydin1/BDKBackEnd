using BDK.Backend.Core.Utilities;
using BDK.Backend.Core.Utilities.Security.Jwt;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;

namespace BDK.Backend.Business.Abstract
{
    public interface IAuthService
    {
        IDataResult<User> Login(UserLoginDto userLoginDto);
        IDataResult<AccessToken> CreateAccessToken(User user);
        IDataResult<User> NewPasswordCreate(CreatePasswordDto resetPassword);
        IDataResult<AccessToken> RefreshToken();
        IDataResult<User> UserEmailControl(UserLoginDto control);
        IResult ForgotPassword(UserLoginDto forgotPassword);
    }
}
