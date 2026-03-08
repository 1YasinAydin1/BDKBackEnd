using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class UserConfiguration : BaseEntityConfiguration<User>
    {
        public override void EntityConfigure(EntityTypeBuilder<User> builder)
        {
            builder.Property(x => x.Email).IsRequired().NVarChar(250);
            builder.Property(x => x.FirstName).IsRequired().NVarChar(250);
            builder.Property(x => x.LastName).IsRequired().NVarChar(250);
            builder.Property(x => x.PhoneNumber).IsRequired().Phone();

            builder.HasOne(pt => pt.Tenant)
                .WithMany(p => p.Users)
                .HasForeignKey(pt => pt.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
