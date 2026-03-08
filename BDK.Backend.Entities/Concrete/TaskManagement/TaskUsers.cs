
using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class TaskUsers : BaseEntity, ITenant
    {
        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid TaskManagementId { get; set; }
        public TaskManagement TaskManagement { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
