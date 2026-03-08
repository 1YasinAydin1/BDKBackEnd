namespace BDK.Backend.Entities.Vms
{
    public class TimeSheetVm
    {
        public Guid Id { get; set; }
        public Guid EmployeeDefinitionId { get; set; }
        public string EmployeeDefinitionFirstName { get; set; }
        public string EmployeeDefinitionLastName { get; set; }
        public byte? TimeSheetStatus { get; set; }
        public DateTime DayDate { get; set; }
        public decimal? Shift { get; set; }
        public bool IsBreakfast { get; set; }
        public bool IsLunch { get; set; }
        public bool IsDinner { get; set; }
        public bool IsBed { get; set; }
    }
}
