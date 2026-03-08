namespace BDK.Backend.Core.Entities.Dtos
{
    public class AuthUserDto
    {
        public string UserEmail { get; set; }
        public string UserName { get; set; }
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public Guid TenantUserId { get; set; }
        public string TenantName { get; set; }
    }
}
