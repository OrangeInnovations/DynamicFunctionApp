using DynamicFunctionApp.Infrastructure;
using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DynamicFunctionApp.Infrastructure.MetaDataTypeConfiguration;

namespace DynamicFunctionApp.DemoData
{
    public class DemoDbContext: DbContext
    {
        public DbSet<Department> DepartmentSet { get; set; }
        public DbSet<Employee> EmployeeSet { get; set; }

        public DemoDbContext(DbContextOptions<DemoDbContext> options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration<Department>(new DepartmentTypeConfiguration());
            modelBuilder.ApplyConfiguration<Employee>(new EmployeeTypeConfiguration());
        }
    }
}
