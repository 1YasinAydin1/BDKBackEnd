namespace BDK.Backend.Entities.Vms
{
    public class UserVm
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CompoundNoun { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime AddDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsInventoryAuthority { get; set; }
        public bool IsProgressPaymentAuthority { get; set; }
    }
    
}
