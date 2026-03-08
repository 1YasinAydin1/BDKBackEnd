namespace BDK.Backend.Entities.Vms
{
    public class DefinitionVm
    {
        public Guid Id { get; set; }
        public byte ModuleType { get; set; }
        public byte DefinitionType { get; set; }
        public string Name { get; set; }
        public string Definition_ { get; set; }
        public string? ParentDefinitionName { get; set; }
        public Guid? DefinitionId { get; set; }
        public DateTime AddDate { get; set; }
        public bool IsActive { get; set; }
    }
}
