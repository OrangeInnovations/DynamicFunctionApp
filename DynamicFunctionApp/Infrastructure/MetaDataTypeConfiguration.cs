using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace DynamicFunctionApp.Infrastructure
{
    internal partial class MetaDataTypeConfiguration : IEntityTypeConfiguration<MetaData>
    {
        public void Configure(EntityTypeBuilder<MetaData> builder)
        {
            //builder.ToTable("Meta", MetaDbContext.DEFAULT_SCHEMA);
            builder.HasKey(c => c.Id);
            builder.Property(o => o.Id).ValueGeneratedOnAdd();

            builder.Property(b => b.EndPoint).IsRequired().HasMaxLength(256);
            builder.Property(b => b.Verb).IsRequired().HasMaxLength(32);
            builder.Property(b => b.DataCategory).IsRequired().HasMaxLength(32);

            builder.Property(b => b.ConnectionId).HasMaxLength(256);
            builder.Property(b => b.ContainerName).HasMaxLength(128);

            builder.Property(b => b.Query).HasMaxLength(8192);
            builder.Property(b=>b.QueryType).HasMaxLength(32);

            builder.HasIndex(u => new { u.EndPoint, u.Verb } ).IsUnique();

            builder.HasMany(p => p.ParamterMetaList).WithOne(c => c.MetaData).HasForeignKey(c => c.MetaId).HasPrincipalKey(p => p.Id);
        }
    }
}