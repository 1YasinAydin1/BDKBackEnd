using BDK.Backend.DataAccess.Concrete.Configuration.Base;
using BDK.Backend.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Entity
{
    public class ExpenseConfiguration : BaseEntityConfiguration<Expense>
    {
        public override void EntityConfigure(EntityTypeBuilder<Expense> builder)
        {
            builder.HasOne(x => x.Location)
                   .WithMany(x => x.ExLocations)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.FileManagement)
                   .WithOne()
                   .HasForeignKey<Expense>(x => x.FileManagementId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Definition)
                   .WithMany(x => x.Expenses)
                   .HasForeignKey(x => x.DefinitionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pt => pt.Tenant)
           .WithMany(p => p.Expenses)
           .HasForeignKey(pt => pt.TenantId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
