using BDK.Backend.Core.Utilities.Security.Jwt;
using System.Security.Claims;

namespace BDK.Backend.Core.Extensions
{
    public static class ClaimExtensions
    {
        public static void AddUserEmail(this ICollection<Claim> claims, string userEmail)
        {
            claims.Add(new Claim(CustomClaimTypes.UserEmail, userEmail));
        }

        public static void AddUserName(this ICollection<Claim> claims, string userName)
        {
            claims.Add(new Claim(CustomClaimTypes.UserName, userName));
        }

        public static void AddUserId(this ICollection<Claim> claims, string userId)
        {
            claims.Add(new Claim(CustomClaimTypes.UserId, userId));
        }

        public static void AddTenantId(this ICollection<Claim> claims, string tenantId)
        {
            claims.Add(new Claim(CustomClaimTypes.TenantId, tenantId));
        }

        public static void AddTenantName(this ICollection<Claim> claims, string tenantName)
        {
            claims.Add(new Claim(CustomClaimTypes.TenantName, tenantName));
        }
    }
}
