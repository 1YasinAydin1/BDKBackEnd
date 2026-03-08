using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class DocumentAddDto
    {
        public string Name { get; set; }
        public IFormFile file { get; set; }
    }
}
