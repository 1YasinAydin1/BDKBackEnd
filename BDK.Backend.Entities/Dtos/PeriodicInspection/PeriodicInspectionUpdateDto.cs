using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class PeriodicInspectionUpdateDto
    {
        public Guid Id { get; set; }
        public DateTime PeriodicStartDate { get; set; }
        public DateTime PeriodicFinishDate { get; set; }
        public IFormFile file { get; set; }
    }
}
