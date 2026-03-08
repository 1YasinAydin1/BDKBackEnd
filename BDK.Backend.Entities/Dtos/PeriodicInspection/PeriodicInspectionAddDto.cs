using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class PeriodicInspectionAddDto
    {
        public Guid LocationId { get; set; }
        public Guid FixtureId { get; set; }
        public Guid SubFixtureId { get; set; }
        public DateTime PeriodicStartDate { get; set; }
        public DateTime PeriodicFinishDate { get; set; }
        public IFormFile? file { get; set; }
    }
}
