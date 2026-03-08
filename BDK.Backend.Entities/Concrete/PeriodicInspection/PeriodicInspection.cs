using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Concrete
{
    public class PeriodicInspection : BaseEntity, ITenant
    {
        public Guid LocationId { get; set; }
        public Definition Location { get; set; }

        public Guid? FileManagementId { get; set; }
        public FileManagement? FileManagement { get; set; }

        public Guid FixtureId { get; set; }
        public Definition Fixture { get; set; }

        public Guid SubFixtureId { get; set; }
        public Definition SubFixture { get; set; }

        public DateTime PeriodicStartDate { get; set; }
        public DateTime PeriodicFinishDate { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
