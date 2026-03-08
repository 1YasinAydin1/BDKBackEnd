using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class DefinitionConfiguration : BaseEntityConfiguration<Definition>
    {
        public override void EntityConfigure(EntityTypeBuilder<Definition> builder)
        {
            builder.Property(x => x.Name).IsRequired().NVarChar(250);
            builder.Property(x => x.Definition_).IsRequired().NVarChar(250);

            builder.HasOne(pt => pt.Tenant)
             .WithMany(p => p.Definitions)
             .HasForeignKey(pt => pt.TenantId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ParentDefinition)
              .WithMany(x => x.ChildDefinitions)
              .HasForeignKey(x => x.DefinitionId)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
