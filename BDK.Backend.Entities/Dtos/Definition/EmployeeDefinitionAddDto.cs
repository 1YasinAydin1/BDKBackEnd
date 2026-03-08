using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class EmployeeDefinitionAddDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime InsuranceEntryDate { get; set; }
        public string Position { get; set; }
        public string Tc { get; set; }
        public Guid LocationId { get; set; }
        public virtual List<IFormFile>? Files { get; set; }
    }
}
