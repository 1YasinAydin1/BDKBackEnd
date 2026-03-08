using Microsoft.AspNetCore.Http;

namespace BDK.Backend.Entities.Dtos
{
    public class ExpenseAddDto
    {
        public Guid DefinitionId { get; set; }
        public Guid LocationId { get; set; }
        public decimal Amount { get; set; }
        public IFormFile? file { get; set; }
    }
}
