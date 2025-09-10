using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynamicFunctionApp.Infrastructure
{
    internal partial class MetaDataTypeConfiguration
    {
        internal class ParamterMetaTypeConfiguration : IEntityTypeConfiguration<ParamterMeta>
        {
            public void Configure(EntityTypeBuilder<ParamterMeta> builder)
            {
               // builder.ToTable("ParamterMeta", MetaDbContext.DEFAULT_SCHEMA);
                builder.HasKey(c => c.Id);
                builder.Property(o => o.Id).ValueGeneratedOnAdd();

                builder.Property(b => b.Name).IsRequired().HasMaxLength(256);
                builder.Property(b => b.TypeName).IsRequired().HasMaxLength(128);

            }
        }
    }
}