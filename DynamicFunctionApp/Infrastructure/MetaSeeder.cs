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
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    Query = "SELECT EmpId, Name, Department FROM dob.Employees WHERE Department = @dept",
                    ParamterMetaList = new List<ParamterMeta>()
                    {
                        new ParamterMeta(){Name ="dept", TypeName="string"}
                    }
                };

                MetaData DeptsMeta = new MetaData()
                {
                    
                    EndPoint = "Depts",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",
                    Query = "SELECT DeptId, Name FROM dob.Departments WHERE DeptId = @deptId",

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
