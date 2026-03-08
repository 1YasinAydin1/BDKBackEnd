namespace BDK.Backend.Entities.Dtos
{
    public class SteelConcreteUpdateDto
    {
        public Guid Id { get; set; }
        public decimal Tonaj { get; set; }
        public decimal Size { get; set; }
        public decimal Diameter { get; set; }
        public Guid LocationId { get; set; }
        public Guid TypeId { get; set; }
    }
}
