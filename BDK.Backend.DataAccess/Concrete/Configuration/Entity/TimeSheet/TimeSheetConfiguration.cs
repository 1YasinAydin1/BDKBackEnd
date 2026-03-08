using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class TimeSheetConfiguration : BaseEntityConfiguration<TimeSheet>
    {
        public override void EntityConfigure(EntityTypeBuilder<TimeSheet> builder)
        {
            builder.HasIndex(ts => new { ts.EmployeeDefinitionId, ts.DayDate }).IsUnique();

            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.TimeSheets)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.EmployeeDefinition)
                .WithMany(p => p.TimeSheets)
                .HasForeignKey(pt => pt.EmployeeDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
