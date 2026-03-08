namespace BDK.Backend.Entities.Vms
{
    public class FileManagementVm
    {
        public Guid Id { get; set; }
        public Guid? EmployeeDefinitionId { get; set; }
        public string Name { get; set; }
        public DateTime AddDate { get; set; }
    }
}
