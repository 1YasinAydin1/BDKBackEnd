using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Concrete
{
    public class FileManagement : BaseEntity, ITenant
    {
        public Guid? EmployeeDefinitionId { get; set; }
        public EmployeeDefinition? EmployeeDefinition { get; set; }

        public BdkModuleEnum FileContent { get; set; }
        public string Name { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

    }
}
