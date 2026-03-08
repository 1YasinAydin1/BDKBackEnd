using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.DataAccess.Concrete.Configuration.Extensions;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class TaskManagementConfiguration : BaseEntityConfiguration<TaskManagement>
    {
        public override void EntityConfigure(EntityTypeBuilder<TaskManagement> builder)
        {
            builder.Property(x => x.JobDescription).NVarChar(254);
            builder.Property(x => x.Explanation).NVarChar(254);


            builder.HasOne(x => x.Location)
                   .WithMany(x => x.TaskLocations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                   .WithMany(x => x.TaskManagements)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.TaskManagements)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
