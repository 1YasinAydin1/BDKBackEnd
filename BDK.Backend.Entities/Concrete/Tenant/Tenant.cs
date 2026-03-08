using BDK.Backend.Core.Entities;

namespace BDK.Backend.Entities.Concrete
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; }
        public string Vkn { get; set; }
        public string? Address { get; set; }
        public string? LogoPath { get; set; }

        public virtual List<User>? Users { get; set; }
        public virtual List<ProgressPayment>? ProgressPayments { get; set; }
        public virtual List<FileManagement>? FileManagements { get; set; }
        public virtual List<Definition>? Definitions { get; set; }
        public virtual List<Expense>? Expenses { get; set; }
        public virtual List<SteelConcrete>? SteelConcretes { get; set; }
        public virtual List<InventoryTracking>? InventoryTrackings { get; set; }
        public virtual List<InventoryUsers>? InventoryUsers { get; set; }
        public virtual List<InventoryReport>? InventoryReports { get; set; }
        public virtual List<TaskManagement>? TaskManagements { get; set; }
        public virtual List<TaskUsers>? TaskUsers { get; set; }
        public virtual List<EmployeeDefinition>? EmployeeDefinitions { get; set; }
        public virtual List<TimeSheet>? TimeSheets { get; set; }
        public virtual List<PeriodicInspection>? PeriodicInspections { get; set; }
        public virtual List<Document>? Documents { get; set; }
    }
    

}
