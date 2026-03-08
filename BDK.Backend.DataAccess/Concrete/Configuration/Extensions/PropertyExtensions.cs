using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BDK.Backend.DataAccess.Concrete.Configuration.Extensions
{
    public static class PropertyExtensions
    {
        public static void Phone<TProperty>(this PropertyBuilder<TProperty> property)
        {
            property.HasColumnType("char(10)");
        }

        public static void Vkn<TProperty>(this PropertyBuilder<TProperty> property)
        {
            property.HasColumnType("varchar(10)");
        }

        public static void Tc<TProperty>(this PropertyBuilder<TProperty> property)
        {
            property.HasColumnType("varchar(11)");
        }

        public static void Date<TProperty>(this PropertyBuilder<TProperty> property)
        {
            property.HasColumnType("datetime").HasDefaultValueSql("getdate()");
        }

        public static void VarChar<TProperty>(this PropertyBuilder<TProperty> property, int size)
        {
            property.HasColumnType($"varchar({size})");
        }

        public static void NVarChar<TProperty>(this PropertyBuilder<TProperty> property, int size)
        {
            property.HasColumnType($"nvarchar({size})");
        }

        public static void Decimal<TProperty>(this PropertyBuilder<TProperty> property, int precision, int size)
        {
            property.HasColumnType($"decimal({precision}, {size})");
        }
    }
}
