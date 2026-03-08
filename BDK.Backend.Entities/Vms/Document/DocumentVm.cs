namespace BDK.Backend.Entities.Vms
{
    public class DocumentVm
    {
        public Guid Id { get; set; }
        public Guid FileManagementId { get; set; }
        public string? Name { get; set; }
        public DateTime AddDate { get; set; }
    }
}
