using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Concrete
{
    public class TaskManagement : BaseEntity, ITenant
    {
        public int TaskCode { get; set; }
        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

        public string JobDescription { get; set; }
        public TaskManagementStatus Status { get; set; }
        public string? Explanation { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public virtual List<TaskUsers> TaskUsers { get; set; }
    }

}
