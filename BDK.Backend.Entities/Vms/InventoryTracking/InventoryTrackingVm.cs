namespace BDK.Backend.Entities.Vms
{
    public class InventoryTrackingVm
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime AddDate { get; set; }

        public Guid LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? LocationDefinition_ { get; set; }

        public string? UpdateUserFirstName { get; set; }
        public string? UpdateUserLastName { get; set; }

        public Guid MainProductTypeId { get; set; }
        public string? MainProductTypeName { get; set; }
        public string? MainProductTypeDefinition_ { get; set; }

        public Guid SubProductTypeId { get; set; }
        public string? SubProductTypeName { get; set; }
        public string? SubProductTypeDefinition_ { get; set; }

        public byte UnitOfMeasurement { get; set; }

        public decimal Quantity { get; set; }
        public decimal MinQuantity { get; set; }
        public List<Guid>? UserIds { get; set; }
        public string? UserNames { get; set; }
    }
}
