using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class EmployeeDefinitionConfiguration : BaseEntityConfiguration<EmployeeDefinition>
    {
        public override void EntityConfigure(EntityTypeBuilder<EmployeeDefinition> builder)
        {
            builder.Property(x => x.FirstName).IsRequired().NVarChar(250);
            builder.Property(x => x.LastName).IsRequired().NVarChar(250);
            builder.Property(x => x.Position).IsRequired().NVarChar(250);
            builder.Property(x => x.Tc).IsRequired().Tc();

            builder.HasOne(x => x.Location)
               .WithMany(x => x.EmployeeDefinitions)
               .HasForeignKey(x => x.LocationId)
               .OnDelete(DeleteBehavior.Restrict);
                    
            builder.HasOne(pt => pt.Tenant)
             .WithMany(p => p.EmployeeDefinitions)
             .HasForeignKey(pt => pt.TenantId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}