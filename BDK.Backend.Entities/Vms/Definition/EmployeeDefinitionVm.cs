using BDK.Backend.Entities.Concrete;

namespace BDK.Backend.Entities.Vms
{
    public class EmployeeDefinitionVm
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime InsuranceEntryDate { get; set; }
        public DateTime? InsuranceExitDate { get; set; }
        public string Position { get; set; }
        public string Tc { get; set; }
        public DateTime AddDate { get; set; }
        public Guid LocationId { get; set; }
        public string LocationDefinition_ { get; set; }
    }
}
