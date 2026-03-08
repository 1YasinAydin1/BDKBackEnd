using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class InventoryUsers : BaseEntity, ITenant
    {
        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid InventoryId { get; set; }
        public InventoryTracking InventoryTracking { get; set; }
        
        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
