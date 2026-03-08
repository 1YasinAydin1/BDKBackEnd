using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class ProgressPaymentAddDto
    {
        public decimal Amount { get; set; }
        public Guid LocationId { get; set; }
        public IFormFile file { get; set; }
        public string Name { get; set; }
    }
}
