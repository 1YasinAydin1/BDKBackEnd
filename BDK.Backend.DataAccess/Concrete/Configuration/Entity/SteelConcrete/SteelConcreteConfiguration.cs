using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class SteelConcreteConfiguration : BaseEntityConfiguration<SteelConcrete>
    {
        public override void EntityConfigure(EntityTypeBuilder<SteelConcrete> builder)
        {
            builder.HasOne(x => x.FileManagement)
                   .WithOne()
                   .HasForeignKey<SteelConcrete>(x => x.FileManagementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Location)
                   .WithMany(x => x.Locations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Type)
                   .WithMany(x => x.Types)
                   .HasForeignKey(x => x.TypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
           .WithMany(p => p.SteelConcretes)
           .HasForeignKey(pt => pt.TenantId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
