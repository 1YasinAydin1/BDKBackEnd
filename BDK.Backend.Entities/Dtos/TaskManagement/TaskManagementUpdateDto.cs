namespace BDK.Backend.Entities.Dtos
{
    public class TaskManagementUpdateDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? JobDescription { get; set; }
        public byte? Status { get; set; }
        public string? Explanation { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Guid>? UserIds { get; set; }
    }

    public class TaskManagementUpdateForUserDto
    {
        public Guid Id { get; set; }
        public byte? Status { get; set; }
        public string? Explanation { get; set; }
    }
}
