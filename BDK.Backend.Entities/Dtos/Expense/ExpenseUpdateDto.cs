namespace BDK.Backend.Entities.Dtos
{
    public class ExpenseUpdateDto
    {
        public Guid Id { get; set; }
        public Guid DefinitionId { get; set; }
        public Guid LocationId { get; set; }
        public decimal Amount { get; set; }
    }
}
