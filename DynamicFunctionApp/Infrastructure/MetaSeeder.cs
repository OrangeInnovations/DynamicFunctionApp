using DynamicFunctionApp.Models;

namespace DynamicFunctionApp.Infrastructure
{
    public class MetaSeeder
    {
        private readonly MetaDbContext metaDbContext;

        public MetaSeeder(MetaDbContext metaDbContext)
        {
            this.metaDbContext = metaDbContext;
        }
        public async Task Seed()
        {
            metaDbContext.Database.EnsureCreated();

            if (!metaDbContext.MetaDataSet.Any())
            {
                MetaData employeesMeta = new MetaData()
                {
                    
                    EndPoint = "employees",
                    Verb ="get",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    //Query = "SELECT EmpId, Name, Department FROM dbo.Employees WHERE Department = @dept",
                    Query = "SELECT e.EmpId, e.Name, d.DeptName from dbo.Employees as e JOIN dbo.Departments AS d ON e.DepartmentId = d.Id where d.DeptName = @dept",
                    QueryType ="inline",
                    ParamterMetaList = new List<ParamterMeta>()
                    {
                        new ParamterMeta(){Name ="dept", TypeName="string"}
                    }
                };

                MetaData DeptsMeta = new MetaData()
                {
                    
                    EndPoint = "Depts",
                    Verb = "get",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    //Query = "SELECT DeptId, Name FROM dbo.Departments WHERE DeptId = @deptId",
                    Query = "SELECT Id, DeptName FROM dbo.Departments WHERE Id = @deptId",
                    QueryType = "inline",
                    ParamterMetaList = new List<ParamterMeta>()
                    {
                        new ParamterMeta(){Name ="deptId", TypeName="int"}
                    }
                };
                try
                {
                    List<MetaData> list = new List<MetaData>();
                    list.Add(employeesMeta);
                    list.Add(DeptsMeta);

                    metaDbContext.MetaDataSet.AddRange(list);
                    await metaDbContext.SaveChangesAsync();
                }
                catch (Exception e)
                {

                    throw;
                }
                
            }
        }
    }
}
