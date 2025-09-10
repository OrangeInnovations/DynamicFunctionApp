using DynamicFunctionApp.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.DemoData
{
    public class DemoSeeder
    {
        private readonly DemoDbContext demoDbContext;

        public DemoSeeder(DemoDbContext demoDbContext)
        {
            this.demoDbContext = demoDbContext;
        }
        public async Task Seed()
        {
            demoDbContext.Database.EnsureCreated();

            if (!demoDbContext.DepartmentSet.Any())
            {
                Department aiDepartment = new Department();
                aiDepartment.DeptName = "AI";
                List<Employee> AIEmployeeList= new List<Employee> { new Employee() { Name ="AI David" }, new Employee() { Name = "AI Santhosh" }, new Employee() { Name = "AI Akshay" } };
                aiDepartment.EmployeeList = AIEmployeeList;

                Department financeDepartment = new Department();
                financeDepartment.DeptName = "Finance";
                List<Employee> financeEmployeeList = new List<Employee> { new Employee() { Name = "Finance David" }, new Employee() { Name = "Finance Santhosh" }, new Employee() { Name = "Finance Akshay" } };
                financeDepartment.EmployeeList = financeEmployeeList;

                try
                {
                    List<Department> list = new List<Department>();
                    list.Add(aiDepartment);
                    list.Add(financeDepartment);

                    demoDbContext.DepartmentSet.AddRange(list);
                    await demoDbContext.SaveChangesAsync();
                }
                catch (Exception e)
                {

                    throw;
                }
            }
        }
    }
}
