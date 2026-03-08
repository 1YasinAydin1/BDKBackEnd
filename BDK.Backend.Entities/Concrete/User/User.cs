using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class User : BaseEntity, IAudit, ITenant
    {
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
        public bool IsProgressPaymentAuthority { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

        public virtual List<InventoryTracking>? InventoryTrackings { get; set; }
        public virtual List<InventoryUsers>? InventoryUsers { get; set; }
        public virtual List<TaskManagement>? TaskManagements { get; set; }
        public virtual List<TaskUsers>? TaskUsers { get; set; }
        
    }
}
