using BDK.Backend.Core.Entities;
using BDK.Backend.Core.Entities.Abstract;
using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Concrete
{
    public class Definition : BaseEntity, ITenant
    {
        public BdkModuleEnum ModuleType { get; set; }
        public DefinitionEnum DefinitionType { get; set; }
        public string Name { get; set; }
        public string Definition_ { get; set; }
        public Guid? DefinitionId { get; set; }

        public Definition? ParentDefinition { get; set; }

        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }

        public virtual List<Expense>? Expenses { get; set; }
        public virtual List<SteelConcrete>? Locations { get; set; }
        public virtual List<SteelConcrete>? Types { get; set; }
        public virtual List<InventoryTracking>? UnitOfMeasurements { get; set; }
        public virtual List<InventoryTracking>? ITLocations { get; set; }
        public virtual List<InventoryTracking>? MainProductTypes { get; set; }
        public virtual List<InventoryTracking>? SubProductTypes { get; set; }
        public virtual List<Definition>? ChildDefinitions { get; set; }
        public virtual List<Expense>? ExLocations { get; set; }
        public virtual List<ProgressPayment>? PLocations { get; set; }
        public virtual List<TaskManagement>? TaskLocations { get; set; }
        public virtual List<EmployeeDefinition>? EmployeeDefinitions { get; set; }
        public virtual List<PeriodicInspection>? PeriodicLocations { get; set; }
        public virtual List<PeriodicInspection>? Fixtures { get; set; }
        public virtual List<PeriodicInspection>? SubFixtures { get; set; }
    }
}
