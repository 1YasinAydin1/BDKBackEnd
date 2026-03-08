namespace BDK.Backend.Core.Entities.Dtos
{
    public class CoreUserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
        public string MobileNumber { get; set; }
    }
}
