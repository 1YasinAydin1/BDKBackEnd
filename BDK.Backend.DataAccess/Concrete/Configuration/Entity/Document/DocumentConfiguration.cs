using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    internal class DocumentConfiguration : BaseEntityConfiguration<Document>
    {
        public override void EntityConfigure(EntityTypeBuilder<Document> builder)
        {
            builder.HasOne(x => x.FileManagement)
                   .WithOne()
                   .HasForeignKey<Document>(x => x.FileManagementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
           .WithMany(p => p.Documents)
           .HasForeignKey(pt => pt.TenantId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
