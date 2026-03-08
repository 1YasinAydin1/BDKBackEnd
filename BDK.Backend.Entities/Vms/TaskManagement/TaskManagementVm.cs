namespace BDK.Backend.Entities.Vms
{
    public class TaskManagementVm
    {
        public Guid Id { get; set; }
        public int TaskCode { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string LocationDefinition_ { get; set; }
        public string JobDescription { get; set; }
        public byte Status { get; set; }
        public string? Explanation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime AddDate { get; set; }
        public List<Guid> UserIds { get; set; }
        public Guid LocationId { get; set; }
        public Guid UserId { get; set; }
        public string? UserNames { get; set; }
    }
}
