using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class TaskUsersConfiguration : BaseEntityConfiguration<TaskUsers>
    {
        public override void EntityConfigure(EntityTypeBuilder<TaskUsers> builder)
        {
            builder.HasKey(su => new { su.TaskManagementId, su.UserId });

            builder.HasOne(su => su.TaskManagement)
                .WithMany(s => s.TaskUsers)
                .HasForeignKey(su => su.TaskManagementId);

            builder.HasOne(su => su.User)
                .WithMany(u => u.TaskUsers)
                .HasForeignKey(su => su.UserId);

            builder.HasOne(pt => pt.Tenant)
                   .WithMany(p => p.TaskUsers)
                   .HasForeignKey(pt => pt.TenantId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
