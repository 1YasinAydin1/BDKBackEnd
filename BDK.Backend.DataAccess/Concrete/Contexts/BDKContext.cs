using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BDK.Backend.DataAccess.Concrete.Contexts
{
    public class BDKContext : DbContext
    {
        public BDKContext() { }

        public BDKContext(DbContextOptions<BDKContext> options)
        : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tenant>().ToTable(nameof(Tenant), "Auth");
            modelBuilder.Entity<User>().ToTable(nameof(User), "Auth");

            modelBuilder.Entity<ProgressPayment>().ToTable(nameof(ProgressPayment), "ProgressPayment");

            modelBuilder.Entity<FileManagement>().ToTable(nameof(FileManagement), "FileManagement");

            modelBuilder.Entity<Definition>().ToTable(nameof(Definition), "Definition");
            modelBuilder.Entity<EmployeeDefinition>().ToTable(nameof(EmployeeDefinition), "Definition");
            
            modelBuilder.Entity<Expense>().ToTable(nameof(Expense), "Expense");

            modelBuilder.Entity<SteelConcrete>().ToTable(nameof(SteelConcrete), "SteelConcrete");
            
            modelBuilder.Entity<InventoryTracking>().ToTable(nameof(InventoryTracking), "InventoryTracking");
            modelBuilder.Entity<InventoryUsers>().ToTable(nameof(InventoryUsers), "InventoryTracking");
            modelBuilder.Entity<InventoryReport>().ToTable(nameof(InventoryReport), "InventoryTracking");

            modelBuilder.Entity<TaskManagement>().ToTable(nameof(TaskManagement), "TaskManagement");
            modelBuilder.Entity<TaskUsers>().ToTable(nameof(TaskUsers), "TaskManagement");

            modelBuilder.Entity<TimeSheet>().ToTable(nameof(TimeSheet), "TimeSheet");

            modelBuilder.Entity<PeriodicInspection>().ToTable(nameof(PeriodicInspection), "PeriodicInspection");
            
            modelBuilder.Entity<Document>().ToTable(nameof(Document), "Document");
            
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
