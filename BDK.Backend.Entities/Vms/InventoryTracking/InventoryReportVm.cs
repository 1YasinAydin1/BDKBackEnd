namespace BDK.Backend.Entities.Vms
{
    public class InventoryReportVm
    {
        public Guid Id { get; set; }
        public DateTime AddDate { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        public string InventoryName { get; set; }
        public string InventoryLocationName { get; set; }
        public byte InventoryUnitOfMeasurement { get; set; }
    }
}
