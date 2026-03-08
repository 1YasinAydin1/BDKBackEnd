using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class InventoryReportConfiguration : BaseEntityConfiguration<InventoryReport>
    {
        public override void EntityConfigure(EntityTypeBuilder<InventoryReport> builder)
        {
            builder.HasOne(su => su.InventoryTracking)
                .WithMany(s => s.InventoryReports)
                .HasForeignKey(su => su.InventoryId);

            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.InventoryReports)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}