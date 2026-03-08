using BDK.Backend.Core.Utilities.Security.Jwt;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace BDK.Backend.Core.Helpers.Concrete
{
    public class HttpAccessorHelper : IHttpAccessorHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpAccessorHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetTenantId()
        {
            var tenantId = GetJwtClaim(CustomClaimTypes.TenantId);
            return string.IsNullOrEmpty(tenantId) ? Guid.Empty : Guid.Parse(tenantId);
        }
        public Guid GetUserId()
        {
            var userId = GetJwtClaim(CustomClaimTypes.UserId);
            return string.IsNullOrEmpty(userId) ? Guid.Empty : Guid.Parse(userId);
        }

        public string GetJwtClaim(string claimType)
        {

           

            return _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == claimType)?.Value;
        }

        public TokenUserInfo? GetUserInfo()
        {
            var userId = GetJwtClaim(CustomClaimTypes.UserId);
            return userId == null ? null : new TokenUserInfo
            {
                UserId = Guid.Parse(userId),
                UserName = GetJwtClaim(CustomClaimTypes.UserName),
                Email = GetJwtClaim(CustomClaimTypes.UserEmail),
                TenantId = Guid.Parse(GetJwtClaim(CustomClaimTypes.TenantId)),
                TenantName = GetJwtClaim(CustomClaimTypes.TenantName),
            };
        }
    }
}
