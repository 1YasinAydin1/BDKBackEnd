namespace BDK.Backend.Entities.Dtos
{
    public class ProgressPaymentUpdateDto
    {
        public Guid Id { get; set; }
        public Guid LocationId { get; set; }
        public decimal Amount { get; set; }
        public string Name { get; set; }
    }
}
