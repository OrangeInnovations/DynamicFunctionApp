using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Infrastructure
{
    public class MetaDbContext: DbContext
    {
        public const string DEFAULT_SCHEMA = "metainfo";

        public DbSet<MetaData> MetaDataSet { get; set; }

        public MetaDbContext(DbContextOptions<MetaDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration<MetaData>(new MetaDataTypeConfiguration());
            //modelBuilder.Entity<MetaData>()
        }
    }
    public class MetaSeeder
    {
        private readonly MetaDbContext metaDbContext;

        public MetaSeeder(MetaDbContext metaDbContext)
        {
            this.metaDbContext = metaDbContext;
        }
        public async Task Seed()
        {
            if(!metaDbContext.MetaDataSet.Any())
            {
                MetaData employeesMeta = new MetaData()
                {
                    Id = 1,
                    EndPoint = "employees",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    Query= "SELECT EmpId, Name, Department FROM dob.Employees WHERE Department = @dept",

                    ParameterNameType = new Dictionary<string, string>
                    {
                        { "dept" ,"string" }
                    }
                };

                MetaData DeptsMeta = new MetaData()
                {
                    Id = 1,
                    EndPoint = "Depts",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    Query = "SELECT DeptId, Name FROM dob.Departments WHERE DeptId = @deptId",

                    ParameterNameType = new Dictionary<string, string>
                    {
                        { "deptId" ,"int" }
                    }
                };
            }
        }
    }
}
