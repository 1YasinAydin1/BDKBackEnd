using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class Document : BaseEntity, ITenant
    {
        public string Name { get; set; }
        public Guid FileManagementId { get; set; }
        public FileManagement FileManagement { get; set; }
        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
