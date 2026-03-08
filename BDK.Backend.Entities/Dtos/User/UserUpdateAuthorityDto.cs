namespace BDK.Backend.Entities.Dtos
{
    public class UserUpdateAuthorityDto
    {
        public Guid Id { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsInventoryAuthority { get; set; }
        public bool IsProgressPaymentAuthority { get; set; }
        
    }
}
