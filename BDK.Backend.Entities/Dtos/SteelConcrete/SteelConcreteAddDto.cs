using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class SteelConcreteAddDto
    {
        public byte SteelOrConcrete { get; set; }
        public decimal Tonaj { get; set; }
        public decimal Size { get; set; }
        public decimal Diameter { get; set; }
        public IFormFile? file { get; set; }

        public Guid LocationId { get; set; }
        public Guid TypeId { get; set; }
    }
}
