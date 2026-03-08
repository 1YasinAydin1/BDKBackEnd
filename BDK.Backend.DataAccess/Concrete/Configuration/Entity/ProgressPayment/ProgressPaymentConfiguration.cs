using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class ProgressPaymentConfiguration : BaseEntityConfiguration<ProgressPayment>
    {
        public override void EntityConfigure(EntityTypeBuilder<ProgressPayment> builder)
        {
            builder.Property(x => x.Name).IsRequired().NVarChar(250);
           builder.HasOne(x => x.Location)
                   .WithMany(x => x.PLocations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.FileManagement)
                   .WithOne()
                   .HasForeignKey<ProgressPayment>(x => x.FileManagementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
           .WithMany(p => p.ProgressPayments)
           .HasForeignKey(pt => pt.TenantId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
