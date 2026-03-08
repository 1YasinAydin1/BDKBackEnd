using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class TenantConfiguration : BaseEntityConfiguration<Tenant>
    {
        public override void EntityConfigure(EntityTypeBuilder<Tenant> builder)
        {
            builder.Property(x => x.Name).IsRequired().NVarChar(250);
            builder.Property(x => x.Vkn).Vkn();
            builder.Property(x => x.Address).NVarChar(500);
            builder.Property(x => x.LogoPath).NVarChar(200);
        }
    }
}
