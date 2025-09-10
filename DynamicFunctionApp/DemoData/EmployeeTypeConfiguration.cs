using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DynamicFunctionApp.DemoData
{
    internal class EmployeeTypeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(c => c.EmpId);
            builder.Property(o => o.EmpId).ValueGeneratedOnAdd();

            builder.Property(b => b.Name).IsRequired().HasMaxLength(256);
        }
    }
}