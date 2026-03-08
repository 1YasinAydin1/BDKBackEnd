using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Dtos
{
    public class InventoryTrackingAddDto
    {
        public Guid LocationId { get; set; }
        public Guid MainProductTypeId { get; set; }
        public Guid SubProductTypeId { get; set; }
        public UnitOfMeasurementEnum UnitOfMeasurement { get; set; }
        public decimal Quantity { get; set; }
        public decimal MinQuantity { get; set; }
        public List<Guid> UserIds { get; set; }
    }
}
