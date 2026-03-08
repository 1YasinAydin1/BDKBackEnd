using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class EmployeeDefinition : BaseEntity, ITenant
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime InsuranceEntryDate { get; set; }
        public DateTime? InsuranceExitDate { get; set; }
        public string Position { get; set; }
        public string Tc { get; set; }

        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

        public virtual List<TimeSheet>? TimeSheets { get; set; }
        public virtual List<FileManagement>? FileManagements { get; set; }
    }
}
