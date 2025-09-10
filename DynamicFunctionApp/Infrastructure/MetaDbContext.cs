using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DynamicFunctionApp.Infrastructure.MetaDataTypeConfiguration;

namespace DynamicFunctionApp.Infrastructure
{
    public class MetaDbContext: DbContext
    {
        public const string DEFAULT_SCHEMA = "metainfo";

        public DbSet<MetaData> MetaDataSet { get; set; }
        public DbSet<ParamterMeta> ParamterMetaSet { get; set; }

        public MetaDbContext(DbContextOptions<MetaDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration<MetaData>(new MetaDataTypeConfiguration());
            modelBuilder.ApplyConfiguration<ParamterMeta>(new ParamterMetaTypeConfiguration());
        }
    }
}
