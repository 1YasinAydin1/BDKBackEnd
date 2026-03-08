using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    internal class PeriodicInspectionConfiguration : BaseEntityConfiguration<PeriodicInspection>
    {
        public override void EntityConfigure(EntityTypeBuilder<PeriodicInspection> builder)
        {
            builder.HasOne(x => x.Location)
                   .WithMany(x => x.PeriodicLocations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Fixture)
                   .WithMany(x => x.Fixtures)
                   .HasForeignKey(x => x.FixtureId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SubFixture)
                   .WithMany(x => x.SubFixtures)
                   .HasForeignKey(x => x.SubFixtureId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.FileManagement)
                   .WithOne()
                   .HasForeignKey<PeriodicInspection>(x => x.FileManagementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
           .WithMany(p => p.PeriodicInspections)
           .HasForeignKey(pt => pt.TenantId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
