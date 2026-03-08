using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Concrete
{
    public class InventoryTracking : BaseEntity, ITenant
    {
        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid MainProductTypeId { get; set; }
        public Definition MainProductType { get; set; }

        public Guid SubProductTypeId { get; set; }
        public Definition SubProductType { get; set; }

        public User? UpdateUser { get; set; }

        public UnitOfMeasurementEnum UnitOfMeasurement { get; set; }

        public decimal Quantity { get; set; }
        public decimal MinQuantity { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
        
        public virtual List<InventoryUsers> InventoryUsers { get; set; }
        public virtual List<InventoryReport> InventoryReports { get; set; }

    }
}
