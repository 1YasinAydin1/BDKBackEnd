using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class FileManagementConfiguration : BaseEntityConfiguration<FileManagement>
    {
        public override void EntityConfigure(EntityTypeBuilder<FileManagement> builder)
        {
            builder.Property(x => x.Name).IsRequired().NVarChar(250);

            builder.HasOne(pt => pt.Tenant)
             .WithMany(p => p.FileManagements)
             .HasForeignKey(pt => pt.TenantId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.EmployeeDefinition)
                    .WithMany(p => p.FileManagements)
                    .HasForeignKey(pt => pt.EmployeeDefinitionId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
