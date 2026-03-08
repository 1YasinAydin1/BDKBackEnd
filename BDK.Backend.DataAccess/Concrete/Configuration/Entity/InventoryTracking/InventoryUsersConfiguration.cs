using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class InventoryUsersConfiguration : BaseEntityConfiguration<InventoryUsers>
    {
        public override void EntityConfigure(EntityTypeBuilder<InventoryUsers> builder)
        {
            builder.HasKey(su => new { su.InventoryId, su.UserId });

            builder.HasOne(su => su.InventoryTracking)
                .WithMany(s => s.InventoryUsers)
                .HasForeignKey(su => su.InventoryId);

            builder.HasOne(su => su.User)
                .WithMany(u => u.InventoryUsers)
                .HasForeignKey(su => su.UserId);


            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.InventoryUsers)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
