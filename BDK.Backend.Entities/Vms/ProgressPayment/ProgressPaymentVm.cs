namespace BDK.Backend.Entities.Vms
{
    public class ProgressPaymentVm
    {
        public Guid Id { get; set; }
        public Guid FileManagementId { get; set; }
        public string? Name { get; set; }
        public decimal Amount { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddDate { get; set; }
        public string? LocationDefinition_ { get; set; }
        public Guid LocationId { get; set; }
    }
}
