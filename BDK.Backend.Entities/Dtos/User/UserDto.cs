namespace BDK.Backend.Entities.Dtos
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Email { get; set; }
        public byte[]? PsrSalt { get; set; }
        public byte[]? PsrHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? PsrGuid { get; set; }
        public DateTime? LastLoginDate { get; set; }       
        public bool IsAdmin { get; set; }
        public bool IsInventoryAuthority { get; set; }
    }
}
