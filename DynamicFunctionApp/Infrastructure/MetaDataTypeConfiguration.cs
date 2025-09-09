using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace DynamicFunctionApp.Infrastructure
{
    internal class MetaDataTypeConfiguration : IEntityTypeConfiguration<MetaData>
    {
        public void Configure(EntityTypeBuilder<MetaData> builder)
        {
            builder.ToTable("Meta", MetaDbContext.DEFAULT_SCHEMA);
            builder.HasKey(c => c.Id);
            builder.Property(o => o.Id)
               .UseHiLo("postseq");

            builder.Property(b => b.EndPoint).IsRequired().HasMaxLength(256);
            builder.Property(b => b.DataCategory).IsRequired().HasMaxLength(32);

            builder.Property(b => b.ConnectionId).HasMaxLength(256);
            builder.Property(b => b.ContainerName).HasMaxLength(128);

            builder.Property(b => b.Query).HasMaxLength(100);

            builder.HasIndex(u => u.EndPoint).IsUnique();

        }
    }
}