using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
namespace BDK.Backend.Entities.Concrete
{
    public class Expense : BaseEntity, ITenant
    {
        public decimal Amount { get; set; }

        public Guid? FileManagementId { get; set; }
        public FileManagement? FileManagement { get; set; }

        public Guid DefinitionId { get; set; }
        public Definition Definition { get; set; }

        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
