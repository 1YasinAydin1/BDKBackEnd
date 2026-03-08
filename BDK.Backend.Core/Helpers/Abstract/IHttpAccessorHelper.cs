
using BDK.Backend.Core.Utilities.Security.Jwt;

namespace BDK.Backend.Core.Helpers
{
    public interface IHttpAccessorHelper
    {
        Guid GetTenantId();

        Guid GetUserId();
        TokenUserInfo? GetUserInfo();
    }
}
