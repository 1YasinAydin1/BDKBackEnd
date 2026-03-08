namespace BDK.Backend.Entities.Vms
{
    public class SteelConcreteVm
    {
        public Guid Id { get; set; }
        public Guid? FileManagementId { get; set; }
        public string? Name { get; set; }
        public string? LocationDefinition_ { get; set; }
        public Guid LocationId { get; set; }
        public string? TypeName { get; set; }
        public Guid TypeId { get; set; }
        public decimal Tonaj { get; set; }
        public decimal Size { get; set; }
        public decimal Diameter { get; set; }
        public byte SteelOrConcrete { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddDate { get; set; }
    }
}
