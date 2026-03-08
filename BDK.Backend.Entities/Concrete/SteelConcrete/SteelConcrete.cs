using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class SteelConcrete : BaseEntity,ITenant
    {
        public byte SteelOrConcrete { get; set; }  // 0 - Steel | 1 - Concrete

        public decimal Tonaj { get; set; }
        public decimal Size { get; set; }
        public decimal Diameter { get; set; }

        public Guid? FileManagementId { get; set; }
        public FileManagement? FileManagement { get; set; }

        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid TypeId { get; set; }
        public Definition Type { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

    }
}
