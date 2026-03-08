using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Dtos
{
    public class TimeSheetAddDto
    {
        public List<TimeSheetContentAddDto> Contents { get; set; }
    }
    public class TimeSheetContentAddDto
    {
        public Guid EmployeeDefinitionId { get; set; }
        public byte? TimeSheetStatus { get; set; }
        public DateTime DayDate { get; set; }
        public decimal? Shift { get; set; }
        public bool IsBreakfast { get; set; }
        public bool IsLunch { get; set; }
        public bool IsDinner { get; set; }
        public bool IsBed { get; set; }
    }
}
