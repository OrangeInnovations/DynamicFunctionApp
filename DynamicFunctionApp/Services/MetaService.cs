using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicFunctionApp.Models;

namespace DynamicFunctionApp.Services
{
    public class MetaService: IMetaService
    {
        public MetaData GetMetaDataByPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            //use path as key to search database or other data source
            if (path.ToLower().StartsWith("employees"))
            {
                return new MetaData()
                {
                    Id = 1,
                    EndPoint = "employees",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",

                    ParameterNameType = new Dictionary<string, string>
                    {
                        {"sqlQuery", "string" },
                        { "dept" ,"string" }
                    }
                };
            }

            if (path.ToLower().StartsWith("depts"))
            {
                return new MetaData()
                {
                    Id = 2,
                    EndPoint ="depts",
                    DataCategory = "Sql",
                    ConnectionId = "HRSQLDB",

                    ParameterNameType = new Dictionary<string, string>
                    {
                        {"sqlQuery", "string" },
                        { "dept" ,"string" }
                    }
                };
            }

            return null;
        }
    }
}
