using BDK.Backend.Core.Entities.Dtos;

namespace BDK.Backend.Core.Utilities.Security.Jwt
{
    public interface IJwtHelper
    {
        AccessToken CreateToken(CoreUserDto user);

    }
}
