namespace BDK.Backend.Core.Utilities.Security.Jwt
{
    public class TokenUserInfo
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
    }
}
