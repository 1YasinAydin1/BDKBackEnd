namespace BDK.Backend.Entities.Dtos
{
    public class InventoryReportAddDto
    {
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        public Guid InventoryId { get; set; }
    }
}
