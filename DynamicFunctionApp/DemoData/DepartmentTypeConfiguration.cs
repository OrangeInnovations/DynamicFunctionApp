using DynamicFunctionApp.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynamicFunctionApp.DemoData
{
    internal class DepartmentTypeConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");

            builder.HasKey(c => c.Id);
            builder.Property(o => o.Id).ValueGeneratedOnAdd();

            builder.Property(b => b.DeptName).IsRequired().HasMaxLength(256);

            builder.HasIndex(u => u.DeptName).IsUnique();

            builder.HasMany(p => p.EmployeeList).WithOne(c => c.Department).HasForeignKey(c => c.DepartmentId).HasPrincipalKey(p => p.Id);
        }
    }
}