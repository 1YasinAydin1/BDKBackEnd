using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Concrete
{
    public class TimeSheet : BaseEntity, ITenant
    {
        public Guid EmployeeDefinitionId { get; set; }
        public EmployeeDefinition EmployeeDefinition { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

        public TimeSheetStatusEnum? TimeSheetStatus { get; set; }
        public DateTime DayDate { get; set; }
        public decimal? Shift { get; set; }
        public bool IsBreakfast { get; set; }
        public bool IsLunch { get; set; }
        public bool IsDinner { get; set; }
        public bool IsBed { get; set; }
    }
}
