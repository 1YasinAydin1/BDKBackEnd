using System.Security.Cryptography;

namespace BDK.Backend.Entities.Vms
{
    public class PeriodicInspectionVm
    {
        public Guid Id { get; set; }
        public Guid? FileManagementId { get; set; }
        public Guid LocationId { get; set; }
        public string? LocationDefinition_ { get; set; }
        public Guid FixtureId { get; set; }
        public string? FixtureDefinition_ { get; set; }
        public Guid SubFixtureId { get; set; }
        public string? SubFixtureDefinition_ { get; set; }
        public DateTime PeriodicStartDate { get; set; }
        public DateTime PeriodicFinishDate { get; set; }
        public DateTime AddDate { get; set; }
    }
}
