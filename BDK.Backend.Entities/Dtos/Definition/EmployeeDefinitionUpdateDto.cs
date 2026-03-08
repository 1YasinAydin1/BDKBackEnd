using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class EmployeeDefinitionUpdateDto
    {
        public Guid Id { get; set; }
        public DateTime InsuranceEntryDate { get; set; }
        public string Position { get; set; }
        public Guid LocationId { get; set; }
    }

    public class EmployeeDefinitionExitUpdateDto
    {
        public Guid Id { get; set; }
        public DateTime InsuranceExitDate { get; set; }
        public virtual List<IFormFile> Files { get; set; }
    }
}
