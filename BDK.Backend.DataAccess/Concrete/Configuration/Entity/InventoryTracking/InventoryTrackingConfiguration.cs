using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class InventoryTrackingConfiguration : BaseEntityConfiguration<InventoryTracking>
    {
        public override void EntityConfigure(EntityTypeBuilder<InventoryTracking> builder)
        {
            builder.HasOne(x => x.Location)
                   .WithMany(x => x.ITLocations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MainProductType)
                   .WithMany(x => x.MainProductTypes)
                   .HasForeignKey(x => x.MainProductTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SubProductType)
                   .WithMany(x => x.SubProductTypes)
                   .HasForeignKey(x => x.SubProductTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.UpdateUser)
                   .WithMany(p => p.InventoryTrackings)
                   .HasForeignKey(pt => pt.UpdateUserId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.InventoryTrackings)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
