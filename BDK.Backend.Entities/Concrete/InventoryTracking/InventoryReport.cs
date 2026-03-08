using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class InventoryReport : BaseEntity, ITenant
    {
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        
        public Guid InventoryId { get; set; }
        public InventoryTracking InventoryTracking { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
